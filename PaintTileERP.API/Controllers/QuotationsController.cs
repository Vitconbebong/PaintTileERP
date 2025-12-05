using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PaintTileERP.Application.DTOs.Sales;
using PaintTileERP.Application.Interfaces;

namespace PaintTileERP.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class QuotationsController : ControllerBase
{
    private readonly IQuotationService _service;

    public QuotationsController(IQuotationService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<IActionResult> CreateQuote([FromBody] CreateQuotationRequest request)
    {
        var result = await _service.CreateQuotationAsync(request);
        return Ok(new { Message = "Tạo báo giá thành công", Code = result.QuotationCode });
    }

    [HttpPost("{id}/convert")]
    public async Task<IActionResult> ConvertToOrder(int id)
    {
        try
        {
            var order = await _service.ConvertToOrderAsync(id);
            return Ok(new { Message = "Đã chuyển thành đơn hàng", OrderCode = order.OrderCode });
        }
        catch (Exception ex)
        {
            return BadRequest(new { Error = ex.Message });
        }
    }
}