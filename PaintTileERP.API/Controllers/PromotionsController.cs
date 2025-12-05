using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PaintTileERP.Application.DTOs.Promotion;
using PaintTileERP.Application.Interfaces;

namespace PaintTileERP.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PromotionsController : ControllerBase
{
    private readonly IPromotionService _service;

    public PromotionsController(IPromotionService service)
    {
        _service = service;
    }

    /// <summary>
    /// Tạo chương trình khuyến mãi mới (Admin).
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([FromBody] CreatePromotionRequest request)
    {
        var result = await _service.CreatePromotionAsync(request);
        return Ok(result);
    }

    /// <summary>
    /// Kiểm tra khuyến mãi cho giỏ hàng (Áp dụng Rule Engine).
    /// </summary>
    [HttpPost("apply")]
    public async Task<IActionResult> ApplyPromotion([FromBody] CartForPromotionDto cart)
    {
        var result = await _service.CalculatePromotionAsync(cart);
        return Ok(result);
    }
}