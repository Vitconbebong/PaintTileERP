using Microsoft.EntityFrameworkCore;
using PaintTileERP.Application.DTOs.MasterData;
using PaintTileERP.Application.Interfaces;
using PaintTileERP.Domain.Entities;
using PaintTileERP.Infrastructure.Persistence;

namespace PaintTileERP.Infrastructure.Services;

public class MasterDataService : IMasterDataService
{
    private readonly PaintTileDbContext _context;

    public MasterDataService(PaintTileDbContext context)
    {
        _context = context;
    }

    // ================= GET =================
    public async Task<List<Category>> GetCategoriesAsync()
        => await _context.Categories.Where(x => x.IsDeleted != true).ToListAsync();

    public async Task<List<Brand>> GetBrandsAsync()
        => await _context.Brands.Where(x => x.IsDeleted != true).ToListAsync();

    public async Task<List<Unit>> GetUnitsAsync()
        => await _context.Units.Where(x => x.IsDeleted != true).ToListAsync();

    public async Task<List<Warehouse>> GetWarehousesAsync()
        => await _context.Warehouses.Where(x => x.IsDeleted != true).ToListAsync();

    public async Task<List<Supplier>> GetSuppliersAsync()
        => await _context.Suppliers.Where(x => x.IsDeleted != true).ToListAsync();

    // ================= CATEGORY =================
    public async Task<Category> CreateCategoryAsync(CreateMasterDataRequest req)
    {
        var item = new Category
        {
            CategoryName = req.Name,
            Slug = req.Name.ToLower().Replace(" ", "-"), // Tạo slug đơn giản
            IsDeleted = false
        };
        _context.Categories.Add(item);
        await _context.SaveChangesAsync();
        return item;
    }

    public async Task<Category> UpdateCategoryAsync(int id, UpdateMasterDataRequest req)
    {
        var item = await _context.Categories.FindAsync(id);
        if (item == null) throw new Exception("Danh mục không tồn tại");

        item.CategoryName = req.Name;
        // item.Slug = ... (Có thể update slug hoặc không tùy logic)

        await _context.SaveChangesAsync();
        return item;
    }

    public async Task DeleteCategoryAsync(int id)
    {
        var item = await _context.Categories.FindAsync(id);
        if (item != null)
        {
            item.IsDeleted = true; // Soft Delete
            await _context.SaveChangesAsync();
        }
    }

    // ================= BRAND =================
    public async Task<Brand> CreateBrandAsync(CreateMasterDataRequest req)
    {
        var item = new Brand
        {
            BrandName = req.Name,
            Origin = req.Description, // Tạm dùng Description làm Origin
            IsDeleted = false
        };
        _context.Brands.Add(item);
        await _context.SaveChangesAsync();
        return item;
    }

    public async Task<Brand> UpdateBrandAsync(int id, UpdateMasterDataRequest req)
    {
        var item = await _context.Brands.FindAsync(id);
        if (item == null) throw new Exception("Thương hiệu không tồn tại");

        item.BrandName = req.Name;
        item.Origin = req.Description;

        await _context.SaveChangesAsync();
        return item;
    }

    public async Task DeleteBrandAsync(int id)
    {
        var item = await _context.Brands.FindAsync(id);
        if (item != null)
        {
            item.IsDeleted = true;
            await _context.SaveChangesAsync();
        }
    }

    // ================= UNIT =================
    public async Task<Unit> CreateUnitAsync(CreateMasterDataRequest req)
    {
        var item = new Unit
        {
            UnitName = req.Name,
            Description = req.Description,
            IsDeleted = false
        };
        _context.Units.Add(item);
        await _context.SaveChangesAsync();
        return item;
    }

    public async Task<Unit> UpdateUnitAsync(int id, UpdateMasterDataRequest req)
    {
        var item = await _context.Units.FindAsync(id);
        if (item == null) throw new Exception("Đơn vị tính không tồn tại");

        item.UnitName = req.Name;
        item.Description = req.Description;

        await _context.SaveChangesAsync();
        return item;
    }

    public async Task DeleteUnitAsync(int id)
    {
        var item = await _context.Units.FindAsync(id);
        if (item != null)
        {
            item.IsDeleted = true;
            await _context.SaveChangesAsync();
        }
    }

    // ================= SUPPLIER =================
    public async Task<Supplier> CreateSupplierAsync(CreateMasterDataRequest req)
    {
        var item = new Supplier
        {
            SupplierName = req.Name,
            ContactPhone = req.Description, // Tạm dùng trường Desc để lưu SĐT nếu có
            IsActive = true,
            IsDeleted = false
        };
        _context.Suppliers.Add(item);
        await _context.SaveChangesAsync();
        return item;
    }
}