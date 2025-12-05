using PaintTileERP.Application.DTOs.MasterData;
using PaintTileERP.Domain.Entities;

namespace PaintTileERP.Application.Interfaces;

public interface IMasterDataService
{
    Task<List<Category>> GetCategoriesAsync();
    Task<List<Brand>> GetBrandsAsync();
    Task<List<Unit>> GetUnitsAsync();
    Task<List<Warehouse>> GetWarehousesAsync(); 
    Task<List<Supplier>> GetSuppliersAsync();
    // --- CATEGORY ---
    Task<Category> CreateCategoryAsync(CreateMasterDataRequest req);
    Task<Category> UpdateCategoryAsync(int id, UpdateMasterDataRequest req);
    Task DeleteCategoryAsync(int id);

    // --- BRAND ---
    Task<Brand> CreateBrandAsync(CreateMasterDataRequest req);
    Task<Brand> UpdateBrandAsync(int id, UpdateMasterDataRequest req);
    Task DeleteBrandAsync(int id);

    // --- UNIT ---
    Task<Unit> CreateUnitAsync(CreateMasterDataRequest req);
    Task<Unit> UpdateUnitAsync(int id, UpdateMasterDataRequest req);
    Task DeleteUnitAsync(int id);

    Task<Supplier> CreateSupplierAsync(CreateMasterDataRequest req);
}