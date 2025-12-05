using System.ComponentModel.DataAnnotations;

namespace PaintTileERP.Application.DTOs.Sales;

public class QuoteItemDto
{
    [Required]
    public int ProductId { get; set; }

    [Required]
    public int UnitId { get; set; }

    [Range(0.0001, double.MaxValue, ErrorMessage = "Số lượng phải lớn hơn 0")]
    public decimal Quantity { get; set; }

    [Range(0, double.MaxValue)]
    public decimal UnitPrice { get; set; }

    [Range(0, double.MaxValue)]
    public decimal Discount { get; set; }
}

public class CreateQuotationRequest
{
    [Required(ErrorMessage = "Phải chọn khách hàng")]
    public int CustomerId { get; set; }

    [Required]
    public DateTime ValidUntil { get; set; } // Hiệu lực đến ngày

    public string Note { get; set; } = string.Empty;

    [Required]
    [MinLength(1, ErrorMessage = "Báo giá phải có sản phẩm")]
    public List<QuoteItemDto> Items { get; set; } = new();
}