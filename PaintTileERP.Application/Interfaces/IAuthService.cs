using PaintTileERP.Application.DTOs.Auth;

namespace PaintTileERP.Application.Interfaces;

public interface IAuthService
{
    Task<AuthResponse> LoginAsync(LoginRequest request);
}