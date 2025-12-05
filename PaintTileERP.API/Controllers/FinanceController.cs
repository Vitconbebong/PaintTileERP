using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PaintTileERP.Application.DTOs.Finance;
using PaintTileERP.Application.Interfaces;

namespace PaintTileERP.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class FinanceController : ControllerBase
{
    private readonly IFinanceService _service;

    public FinanceController(IFinanceService service)
    {
        _service = service;
    }

    /// <summary>
    /// Lập phiếu Thu/Chi thủ công (Thu nợ, Trả nợ NCC, Chi phí khác).
    /// </summary>
    [HttpPost("transaction")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateTransaction([FromBody] CreateTransactionRequest request)
    {
        try
        {
            var code = await _service.CreateTransactionAsync(request);
            return Ok(new { Message = "Tạo phiếu thành công", VoucherCode = code });
        }
        catch (Exception ex)
        {
            return BadRequest(new { Error = ex.Message });
        }
    }
}