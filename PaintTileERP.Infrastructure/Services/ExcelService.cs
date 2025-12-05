using Microsoft.EntityFrameworkCore;
using MiniExcelLibs;
using PaintTileERP.Application.DTOs.Excel;
using PaintTileERP.Application.Interfaces;
using PaintTileERP.Domain.Entities;
using PaintTileERP.Infrastructure.Persistence;

namespace PaintTileERP.Infrastructure.Services;

public class ExcelService : IExcelService
{
    private readonly PaintTileDbContext _context;

    public ExcelService(PaintTileDbContext context)
    {
        _context = context;
    }

    public async Task<byte[]> GenerateTemplateAsync()
    {
        var sampleData = new List<ProductImportDto>
        {
            new ProductImportDto { Sku = "GACH-DEMO-01", ProductName = "Gạch Mẫu 1", CategoryId = 1, BrandId = 1, BaseUnitId = 1, ImportPrice = 100000, RetailPrice = 150000 },
            new ProductImportDto { Sku = "SON-DEMO-02", ProductName = "Sơn Mẫu 2", CategoryId = 2, BrandId = 2, BaseUnitId = 4, ImportPrice = 2000000, RetailPrice = 2500000 }
        };

        using var stream = new MemoryStream();
        await stream.SaveAsAsync(sampleData);
        return stream.ToArray();
    }

    public async Task<ImportResultDto> ImportProductsAsync(Stream fileStream)
    {
        // 1. Đọc file
        var rows = fileStream.Query<ProductImportDto>().ToList();
        if (!rows.Any()) return new ImportResultDto { IsSuccess = false, Message = "File Excel trống" };

        var errorRows = new List<ProductImportErrorDto>();
        var validProducts = new List<Product>();

        // 2. Cache dữ liệu tham chiếu (Để check ID tồn tại không)
        var categoryIds = await _context.Categories.Select(c => c.Id).ToListAsync();
        var brandIds = await _context.Brands.Select(b => b.Id).ToListAsync();
        var unitIds = await _context.Units.Select(u => u.Id).ToListAsync();
        // Lấy danh sách SKU hiện có để check trùng/update
        var existingProducts = await _context.Products.ToDictionaryAsync(p => p.Sku);

        // 3. Duyệt từng dòng để Validate
        foreach (var row in rows)
        {
            var errors = new List<string>();

            // Validate dữ liệu
            if (string.IsNullOrWhiteSpace(row.Sku)) errors.Add("Thiếu SKU");
            if (string.IsNullOrWhiteSpace(row.ProductName)) errors.Add("Thiếu Tên SP");
            if (row.ImportPrice < 0) errors.Add("Giá nhập âm");
            if (row.RetailPrice < 0) errors.Add("Giá bán âm");

            // Validate khóa ngoại
            if (!categoryIds.Contains(row.CategoryId)) errors.Add($"Danh mục ID {row.CategoryId} ko tồn tại");
            if (!brandIds.Contains(row.BrandId)) errors.Add($"Thương hiệu ID {row.BrandId} ko tồn tại");
            if (!unitIds.Contains(row.BaseUnitId)) errors.Add($"Đơn vị ID {row.BaseUnitId} ko tồn tại");

            // Nếu có lỗi -> Đẩy vào danh sách lỗi
            if (errors.Any())
            {
                errorRows.Add(new ProductImportErrorDto
                {
                    Sku = row.Sku,
                    ProductName = row.ProductName,
                    CategoryId = row.CategoryId,
                    BrandId = row.BrandId,
                    BaseUnitId = row.BaseUnitId,
                    ImportPrice = row.ImportPrice,
                    RetailPrice = row.RetailPrice,
                    ErrorReason = string.Join("; ", errors)
                });
                continue;
            }

            // Nếu đúng -> Chuẩn bị Insert/Update
            if (existingProducts.ContainsKey(row.Sku))
            {
                // Update: Lấy object cũ ra cập nhật
                var p = existingProducts[row.Sku];
                p.ProductName = row.ProductName;
                p.CategoryId = row.CategoryId;
                p.BrandId = row.BrandId;
                p.BaseUnitId = row.BaseUnitId;
                p.ImportPrice = row.ImportPrice;
                p.RetailPrice = row.RetailPrice;
                // EF Core đã track object này, nên save sẽ tự update
            }
            else
            {
                // Insert: Tạo object mới
                var newP = new Product
                {
                    Sku = row.Sku,
                    ProductName = row.ProductName,
                    CategoryId = row.CategoryId,
                    BrandId = row.BrandId,
                    BaseUnitId = row.BaseUnitId,
                    ImportPrice = row.ImportPrice,
                    RetailPrice = row.RetailPrice,
                    IsActive = true,
                    IsDeleted = false,
                    CreatedDate = DateTime.Now
                };
                validProducts.Add(newP);
                // Thêm vào dictionary để check trùng ngay trong file này (nếu file có 2 dòng cùng SKU mới)
                existingProducts.Add(row.Sku, newP);
            }
        }

        // 4. Nếu có lỗi -> Trả về file Excel lỗi, KHÔNG LƯU GÌ CẢ (An toàn)
        if (errorRows.Any())
        {
            using var stream = new MemoryStream();
            await stream.SaveAsAsync(errorRows);
            return new ImportResultDto
            {
                IsSuccess = false,
                Message = $"Phát hiện {errorRows.Count} dòng lỗi. Vui lòng tải file đính kèm để sửa.",
                ErrorFile = stream.ToArray(),
                ErrorFileName = $"Loi_Nhap_Hang_{DateTime.Now:HHmm}.xlsx"
            };
        }

        // 5. Nếu ngon lành -> Lưu DB
        if (validProducts.Any())
        {
            _context.Products.AddRange(validProducts);
        }

        // Ghi Log lịch sử
        _context.ImportHistories.Add(new ImportHistory
        {
            FileName = "Bulk Import",
            ImportType = "PRODUCT",
            TotalRows = rows.Count,
            SuccessRows = rows.Count,
            UploadedBy = "Admin",
            UploadedTime = DateTime.Now
        });

        await _context.SaveChangesAsync();

        return new ImportResultDto
        {
            IsSuccess = true,
            Message = $"Nhập thành công {rows.Count} sản phẩm!",
            SuccessCount = rows.Count
        };
    }
}