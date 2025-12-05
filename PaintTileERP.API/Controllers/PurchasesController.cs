using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PaintTileERP.Application.DTOs.Purchase;
using PaintTileERP.Application.Interfaces;

namespace PaintTileERP.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class PurchasesController : ControllerBase
{
    private readonly IPurchaseService _service;

    public PurchasesController(IPurchaseService service)
    {
        _service = service;
    }

    /// <summary>
    /// Tạo Đơn đặt hàng gửi Nhà cung cấp (PO).
    /// </summary>
    [HttpPost("po")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> CreatePO([FromBody] CreatePoRequest request)
    {
        var po = await _service.CreatePoAsync(request);
        return Ok(new { Message = "Đã tạo đơn đặt hàng", PoCode = po.PoCode });
    }

    /// <summary>
    /// Nhập kho dựa trên PO (Goods Receipt).
    /// </summary>
    [HttpPost("receive")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ReceiveGoods([FromBody] ReceiveGoodsRequest request)
    {
        try
        {
            var grCode = await _service.ReceiveGoodsAsync(request);
            return Ok(new { Message = "Nhập kho thành công", GrCode = grCode });
        }
        catch (Exception ex)
        {
            return BadRequest(new { Error = ex.Message });
        }
    }
}