using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PaintTileERP.Application.DTOs.Bulk;
using PaintTileERP.Application.Interfaces;

namespace PaintTileERP.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize(Roles = "Admin")] // Chỉ Admin được dùng chức năng nguy hiểm này
public class BulkController : ControllerBase
{
    private readonly IBulkService _service;

    public BulkController(IBulkService service)
    {
        _service = service;
    }

    /// <summary>
    /// Xóa mềm (Soft Delete) nhiều sản phẩm cùng lúc.
    /// </summary>
    [HttpPost("delete")]
    public async Task<IActionResult> BulkDelete([FromBody] BulkDeleteRequest req)
    {
        var count = await _service.BulkDeleteProductsAsync(req.Ids);
        return Ok(new { Message = $"Đã xóa {count} sản phẩm" });
    }

    /// <summary>
    /// Cập nhật giá hàng loạt theo phần trăm (%).
    /// </summary>
    [HttpPost("update-price")]
    public async Task<IActionResult> BulkUpdatePrice([FromBody] BulkUpdatePriceRequest req)
    {
        var count = await _service.BulkUpdatePriceAsync(req);
        return Ok(new { Message = $"Đã cập nhật giá cho {count} sản phẩm" });
    }

    /// <summary>
    /// Lấy dữ liệu để in Tem Mã Vạch (Barcode).
    /// </summary>
    [HttpPost("barcode-data")]
    public async Task<IActionResult> GetBarcodeData([FromBody] List<int> ids)
    {
        var data = await _service.GetBarcodeDataAsync(ids);
        return Ok(data);
    }
}