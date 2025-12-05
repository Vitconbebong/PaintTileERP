using Microsoft.AspNetCore.Mvc;
using PaintTileERP.Application.DTOs.Storefront;
using PaintTileERP.Application.Interfaces;
using System.Security.Claims;

namespace PaintTileERP.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class StorefrontController : ControllerBase
{
    private readonly IStorefrontService _service;

    public StorefrontController(IStorefrontService service)
    {
        _service = service;
    }

    // --- PUBLIC: Ai cũng xem được ---
    [HttpGet("products")]
    public async Task<IActionResult> GetProducts([FromQuery] ProductFilterRequest request)
    {
        var data = await _service.GetProductsAsync(request);
        return Ok(data);
    }

    [HttpGet("products/{id}")]
    public async Task<IActionResult> GetProductDetail(int id)
    {
        var data = await _service.GetProductDetailAsync(id);
        return data != null ? Ok(data) : NotFound();
    }

    // --- AUTH ---
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] CustomerLoginRequest request)
    {
        try { return Ok(await _service.LoginAsync(request)); }
        catch (Exception ex) { return BadRequest(new { Error = ex.Message }); }
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] CustomerRegisterRequest request)
    {
        try { return Ok(await _service.RegisterAsync(request)); }
        catch (Exception ex) { return BadRequest(new { Error = ex.Message }); }
    }

    // --- CART ---
    // Hỗ trợ cả Khách vãng lai (Gửi CookieId) và Khách đăng nhập (Lấy ID từ Token)
    [HttpPost("cart")]
    public async Task<IActionResult> AddToCart([FromBody] AddToCartRequest request)
    {
        // Nếu có Token, ưu tiên lấy ID từ Token
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!string.IsNullOrEmpty(userId)) request.CustomerId = int.Parse(userId);

        await _service.AddToCartAsync(request);
        return Ok(new { Message = "Đã thêm vào giỏ" });
    }

    [HttpGet("cart")]
    public async Task<IActionResult> GetCart([FromQuery] string? cookieId)
    {
        int? customerId = null;
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!string.IsNullOrEmpty(userId)) customerId = int.Parse(userId);

        var data = await _service.GetCartAsync(cookieId, customerId);
        return Ok(data);
    }
}