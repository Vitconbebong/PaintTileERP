using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using PaintTileERP.Application.DTOs.Auth;
using PaintTileERP.Application.Interfaces;
using PaintTileERP.Domain.Entities;
using PaintTileERP.Infrastructure.Persistence;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace PaintTileERP.Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly PaintTileDbContext _context;
    private readonly IConfiguration _config;
    private readonly IHttpContextAccessor _httpContextAccessor; // Thêm cái này để lấy IP

    public AuthService(
        PaintTileDbContext context,
        IConfiguration config,
        IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        _config = config;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request)
    {
        // 1. Tìm user (kèm Role)
        var user = await _context.Users
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Username == request.Username);

        // 2. Validate Password
        // (Lưu ý: Thực tế PasswordHash nên dùng BCrypt để so sánh, ở đây demo so sánh chuỗi thô)
        if (user == null || user.PasswordHash != request.Password)
        {
            throw new Exception("Tài khoản hoặc mật khẩu không đúng!");
        }

        if (user.IsActive == false) throw new Exception("Tài khoản đã bị khóa!");

        // 3. Tạo Access Token (JWT) - Thời hạn ngắn (VD: 2 tiếng)
        var accessToken = GenerateJwtToken(user);

        // 4. Tạo Refresh Token - Thời hạn dài (VD: 7 ngày)
        var refreshTokenStr = GenerateRefreshTokenString();

        // 5. Lưu Refresh Token vào Database
        var refreshTokenEntity = new RefreshToken
        {
            UserId = user.Id,
            Token = refreshTokenStr,
            ExpiresAt = DateTime.Now.AddDays(7), // Hết hạn sau 7 ngày
            CreatedAt = DateTime.Now,
            CreatedByIp = GetIpAddress(),
            RevokedAt = null // Chưa bị thu hồi
        };

        _context.RefreshTokens.Add(refreshTokenEntity);

        // (Optional: Xóa bớt các token cũ đã hết hạn của user này để dọn dẹp DB)
        // RemoveOldRefreshTokens(user.Id);

        await _context.SaveChangesAsync();

        return new AuthResponse
        {
            Token = accessToken,
            RefreshToken = refreshTokenStr,
            FullName = user.FullName ?? user.Username,
            Role = user.Role?.RoleName ?? "Staff"
        };
    }

    // --- CÁC HÀM HỖ TRỢ ---

    private string GenerateJwtToken(dynamic user)
    {
        var jwtKey = _config["Jwt:Key"];
        if (string.IsNullOrEmpty(jwtKey)) throw new Exception("Chưa cấu hình Jwt:Key trong appsettings.json");

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Role, user.Role?.RoleName ?? "Staff")
        };

        var durationStr = _config["Jwt:DurationInMinutes"] ?? "120";
        if (!double.TryParse(durationStr, out double duration)) duration = 120;

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.Now.AddMinutes(duration),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private string GenerateRefreshTokenString()
    {
        // Tạo chuỗi ngẫu nhiên an toàn (Cryptographically secure)
        var randomNumber = new byte[64];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(randomNumber);
        return Convert.ToBase64String(randomNumber);
    }

    private string GetIpAddress()
    {
        // Lấy IP của người dùng đang request
        if (_httpContextAccessor.HttpContext?.Request.Headers.ContainsKey("X-Forwarded-For") == true)
            return _httpContextAccessor.HttpContext.Request.Headers["X-Forwarded-For"].ToString();

        return _httpContextAccessor.HttpContext?.Connection?.RemoteIpAddress?.MapToIPv4().ToString() ?? "Unknown";
    }
}