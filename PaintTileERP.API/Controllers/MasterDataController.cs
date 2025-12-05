using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PaintTileERP.Application.DTOs.MasterData;
using PaintTileERP.Application.Interfaces;

namespace PaintTileERP.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize] // Bảo vệ toàn bộ API
public class MasterDataController : ControllerBase
{
    private readonly IMasterDataService _service;

    public MasterDataController(IMasterDataService service)
    {
        _service = service;
    }

    // ================= GET (Lấy danh sách) =================

    [HttpGet("categories")]
    public async Task<IActionResult> GetCategories() => Ok(await _service.GetCategoriesAsync());

    [HttpGet("brands")]
    public async Task<IActionResult> GetBrands() => Ok(await _service.GetBrandsAsync());

    [HttpGet("units")]
    public async Task<IActionResult> GetUnits() => Ok(await _service.GetUnitsAsync());

    [HttpGet("warehouses")]
    public async Task<IActionResult> GetWarehouses() => Ok(await _service.GetWarehousesAsync());

    [HttpGet("suppliers")]
    public async Task<IActionResult> GetSuppliers() => Ok(await _service.GetSuppliersAsync());

    // ================= CREATE (Thêm mới) =================

    [HttpPost("categories")]
    public async Task<IActionResult> CreateCategory([FromBody] CreateMasterDataRequest req)
        => Ok(await _service.CreateCategoryAsync(req));

    [HttpPost("brands")]
    public async Task<IActionResult> CreateBrand([FromBody] CreateMasterDataRequest req)
        => Ok(await _service.CreateBrandAsync(req));

    [HttpPost("units")]
    public async Task<IActionResult> CreateUnit([FromBody] CreateMasterDataRequest req)
        => Ok(await _service.CreateUnitAsync(req));

    // ================= UPDATE (Cập nhật) =================

    [HttpPut("categories/{id}")]
    public async Task<IActionResult> UpdateCategory(int id, [FromBody] UpdateMasterDataRequest req)
        => Ok(await _service.UpdateCategoryAsync(id, req));

    [HttpPut("brands/{id}")]
    public async Task<IActionResult> UpdateBrand(int id, [FromBody] UpdateMasterDataRequest req)
        => Ok(await _service.UpdateBrandAsync(id, req));

    [HttpPut("units/{id}")]
    public async Task<IActionResult> UpdateUnit(int id, [FromBody] UpdateMasterDataRequest req)
        => Ok(await _service.UpdateUnitAsync(id, req));

    // ================= DELETE (Xóa) =================

    [HttpDelete("categories/{id}")]
    public async Task<IActionResult> DeleteCategory(int id)
    {
        await _service.DeleteCategoryAsync(id);
        return Ok(new { Message = "Đã xóa danh mục" });
    }

    [HttpDelete("brands/{id}")]
    public async Task<IActionResult> DeleteBrand(int id)
    {
        await _service.DeleteBrandAsync(id);
        return Ok(new { Message = "Đã xóa thương hiệu" });
    }

    [HttpDelete("units/{id}")]
    public async Task<IActionResult> DeleteUnit(int id)
    {
        await _service.DeleteUnitAsync(id);
        return Ok(new { Message = "Đã xóa đơn vị tính" });
    }

    [HttpPost("suppliers")]
    public async Task<IActionResult> CreateSupplier([FromBody] CreateMasterDataRequest req)
        => Ok(await _service.CreateSupplierAsync(req));
}