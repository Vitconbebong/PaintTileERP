using System.ComponentModel.DataAnnotations;

namespace PaintTileERP.Application.DTOs.Product;

public class ProductAttributeDto
{
    public string Key { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
}

public class CreateProductRequest
{
    public string? SKU { get; set; } // Nullable để tự sinh

    [Required(ErrorMessage = "Tên sản phẩm bắt buộc nhập")]
    public string ProductName { get; set; } = string.Empty;

    [Required]
    public int CategoryId { get; set; }

    [Required]
    public int BrandId { get; set; }

    [Required]
    public int BaseUnitId { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "Giá nhập không được âm")]
    public decimal ImportPrice { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "Giá bán không được âm")]
    public decimal RetailPrice { get; set; }

    public List<ProductAttributeDto>? Attributes { get; set; }

    public string? ImageThumbnail { get; set; }
}