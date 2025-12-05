using PaintTileERP.Application.DTOs.Product;
using PaintTileERP.Domain.Entities; 
namespace PaintTileERP.Application.Interfaces;

public interface IProductService
{
    Task<List<Product>> GetAllProductsAsync();
    Task<Product?> GetProductByIdAsync(int id);
    Task<Product> CreateProductAsync(CreateProductRequest request);
    Task DeleteProductAsync(int id);
    Task<bool> UpdatePriceAsync(int productId, decimal newPrice, string priceType); // priceType: RETAIL, IMPORT
    Task<List<ProductPriceHistoryDto>> GetPriceHistoryAsync(int productId);
}