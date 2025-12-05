using Microsoft.AspNetCore.Mvc;
using PaintTileERP.Application.DTOs.Auth;
using PaintTileERP.Application.Interfaces;

namespace PaintTileERP.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    /// <summary>
    /// Đăng nhập hệ thống (Dành cho Nhân viên/Admin).
    /// </summary>
    /// <param name="request">Username và Password.</param>
    /// <returns>Token JWT và thông tin user.</returns>
    [HttpPost("login")]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        try
        {
            var result = await _authService.LoginAsync(request);
            return Ok(result);
        }
        catch (Exception ex)
        {
            // Trả về lỗi 400 nếu sai pass hoặc tài khoản khóa
            return BadRequest(new { Error = ex.Message });
        }
    }
}