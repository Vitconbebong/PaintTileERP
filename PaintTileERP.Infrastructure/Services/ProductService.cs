using Microsoft.EntityFrameworkCore;
using PaintTileERP.Application.DTOs.Product;
using PaintTileERP.Application.Interfaces;
using PaintTileERP.Domain.Entities;
using PaintTileERP.Infrastructure.Persistence;
using System.Text.Json;

namespace PaintTileERP.Infrastructure.Services;

public class ProductService : IProductService
{
    private readonly PaintTileDbContext _context;

    public ProductService(PaintTileDbContext context)
    {
        _context = context;
    }

    public async Task<List<Product>> GetAllProductsAsync()
    {
        return await _context.Products
            .Include(p => p.Category)
            .Include(p => p.Brand)
            .Include(p => p.BaseUnit)
            .Where(p => p.IsDeleted == false)
            .OrderByDescending(p => p.CreatedDate)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<Product?> GetProductByIdAsync(int id)
    {
        return await _context.Products
            .Include(p => p.ProductUnitConversions)
            .FirstOrDefaultAsync(p => p.Id == id && p.IsDeleted == false);
    }

    public async Task<Product> CreateProductAsync(CreateProductRequest request)
    {
        string finalSku = request.SKU ?? "";

        // 1. Auto Generate SKU nếu trống
        if (string.IsNullOrWhiteSpace(finalSku))
        {
            finalSku = await GenerateAutoSkuAsync();
        }

        // 2. Chuẩn bị Attributes JSON (FIX LỖI: Khai báo biến này trước khi dùng)
        string attributesJson = "[]";
        if (request.Attributes != null && request.Attributes.Any())
        {
            attributesJson = JsonSerializer.Serialize(request.Attributes);
        }

        // 3. Kiểm tra trùng SKU (Bao gồm cả sản phẩm đã xóa)
        // Sử dụng IgnoreQueryFilters để tìm cả những dòng IsDeleted = true
        var existingProduct = await _context.Products
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(p => p.Sku == finalSku);

        if (existingProduct != null)
        {
            if (existingProduct.IsDeleted == true)
            {
                // TRƯỜNG HỢP A: Đã xóa -> HỒI SINH (Restore)
                existingProduct.IsDeleted = false;
                existingProduct.IsActive = true;
                existingProduct.ProductName = request.ProductName;
                existingProduct.CategoryId = request.CategoryId;
                existingProduct.BrandId = request.BrandId;
                existingProduct.BaseUnitId = request.BaseUnitId;
                existingProduct.ImportPrice = request.ImportPrice;
                existingProduct.RetailPrice = request.RetailPrice;
                existingProduct.AttributesJson = attributesJson; // Cập nhật thuộc tính mới
                existingProduct.ImageThumbnail = request.ImageThumbnail;
                existingProduct.CreatedDate = DateTime.Now; // Làm mới ngày tạo

                // Lưu lịch sử giá mới
                _context.ProductPrices.Add(new ProductPrice
                {
                    Product = existingProduct,
                    PriceType = "RETAIL",
                    Price = request.RetailPrice,
                    EffectiveFrom = DateTime.Now,
                    CreatedBy = "System"
                });

                await _context.SaveChangesAsync();
                return existingProduct;
            }
            else
            {
                // TRƯỜNG HỢP B: Đang tồn tại -> Báo lỗi
                throw new Exception($"Mã SKU '{finalSku}' đã tồn tại!");
            }
        }

        // 4. Nếu chưa có -> Tạo mới hoàn toàn
        var product = new Product
        {
            Sku = finalSku,
            ProductName = request.ProductName,
            CategoryId = request.CategoryId,
            BrandId = request.BrandId,
            BaseUnitId = request.BaseUnitId,
            ImportPrice = request.ImportPrice,
            RetailPrice = request.RetailPrice,
            AttributesJson = attributesJson, // Biến này đã được khai báo ở bước 2
            ImageThumbnail = request.ImageThumbnail,
            IsActive = true,
            IsDeleted = false,
            CreatedDate = DateTime.Now
        };

        _context.Products.Add(product);

        // Ghi lịch sử giá ban đầu
        _context.ProductPrices.Add(new ProductPrice
        {
            Product = product,
            PriceType = "RETAIL",
            Price = request.RetailPrice,
            EffectiveFrom = DateTime.Now,
            CreatedBy = "System"
        });

        await _context.SaveChangesAsync();
        return product;
    }

    public async Task DeleteProductAsync(int id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product == null) throw new Exception("Sản phẩm không tồn tại");

        // Kiểm tra ràng buộc trước khi xóa
        bool hasOrders = await _context.OrderDetails.AnyAsync(od => od.ProductId == id);
        bool hasStock = await _context.Inventories.AnyAsync(i => i.ProductId == id && i.Quantity > 0);

        if (hasStock)
        {
            throw new Exception("Sản phẩm đang còn tồn kho, không thể xóa!");
        }

        // Luôn dùng Soft Delete để an toàn
        product.IsDeleted = true;
        await _context.SaveChangesAsync();
    }

    public async Task<bool> UpdatePriceAsync(int productId, decimal newPrice, string priceType)
    {
        var product = await _context.Products.FindAsync(productId);
        if (product == null) throw new Exception("Không tìm thấy sản phẩm");

        if (priceType == "RETAIL") product.RetailPrice = newPrice;
        else if (priceType == "IMPORT") product.ImportPrice = newPrice;

        var history = new ProductPrice
        {
            ProductId = productId,
            PriceType = priceType,
            Price = newPrice,
            EffectiveFrom = DateTime.Now,
            CreatedBy = "System"
        };
        _context.ProductPrices.Add(history);

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<List<ProductPriceHistoryDto>> GetPriceHistoryAsync(int productId)
    {
        return await _context.ProductPrices
            .Where(x => x.ProductId == productId)
            .OrderByDescending(x => x.EffectiveFrom)
            .Select(x => new ProductPriceHistoryDto
            {
                EffectiveFrom = x.EffectiveFrom,
                Price = x.Price,
                PriceType = x.PriceType,
                UpdatedBy = x.CreatedBy ?? "System"
            })
            .AsNoTracking()
            .ToListAsync();
    }

    private async Task<string> GenerateAutoSkuAsync()
    {
        int nextNumber = 1;
        string prefix = "SP-";

        var lastSku = await _context.Products
            .IgnoreQueryFilters() // Xét cả mã đã xóa để tránh trùng khi sinh mã mới
            .Where(p => p.Sku.StartsWith(prefix))
            .OrderByDescending(p => p.Sku)
            .Select(p => p.Sku)
            .FirstOrDefaultAsync();

        if (lastSku != null && lastSku.Length > prefix.Length)
        {
            // Lấy phần số đuôi: SP-00005 -> 5
            // Cắt bỏ prefix "SP-"
            string numberPart = lastSku.Substring(prefix.Length);
            if (int.TryParse(numberPart, out int lastNum))
            {
                nextNumber = lastNum + 1;
            }
        }

        return $"{prefix}{nextNumber:D5}";
    }
}