using PaintTileERP.Application.DTOs.Auth; // Dùng chung AuthResponse
using PaintTileERP.Application.DTOs.Storefront;

namespace PaintTileERP.Application.Interfaces;

public interface IStorefrontService
{
    // Sản phẩm
    Task<List<ProductCardDto>> GetProductsAsync(ProductFilterRequest request);
    Task<ProductCardDto?> GetProductDetailAsync(int id);

    // Auth Khách hàng
    Task<AuthResponse> RegisterAsync(CustomerRegisterRequest request);
    Task<AuthResponse> LoginAsync(CustomerLoginRequest request);

    // Giỏ hàng
    Task AddToCartAsync(AddToCartRequest request);
    Task<List<CartItemDto>> GetCartAsync(string? cookieId, int? customerId);
    Task RemoveFromCartAsync(int productId, string? cookieId, int? customerId);
}