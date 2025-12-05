namespace PaintTileERP.Application.DTOs.Product;

public class ProductPriceHistoryDto
{
    public DateTime EffectiveFrom { get; set; }
    public decimal Price { get; set; }
    public string PriceType { get; set; } = string.Empty; // RETAIL, IMPORT
    public string UpdatedBy { get; set; } = string.Empty;
}