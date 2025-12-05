using System.ComponentModel.DataAnnotations;

namespace PaintTileERP.Application.DTOs.Purchase;

public class PoItemDto
{
    [Required]
    public int ProductId { get; set; }

    [Required]
    public int UnitId { get; set; }

    [Range(0.0001, double.MaxValue, ErrorMessage = "Số lượng đặt phải lớn hơn 0")]
    public decimal Quantity { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "Đơn giá không được âm")]
    public decimal UnitPrice { get; set; } // Giá đặt mua dự kiến
}

public class CreatePoRequest
{
    [Required(ErrorMessage = "Phải chọn Nhà cung cấp")]
    public int SupplierId { get; set; }

    public DateTime? ExpectedDate { get; set; }

    public string Note { get; set; } = string.Empty;

    [Required]
    [MinLength(1, ErrorMessage = "Đơn đặt hàng phải có ít nhất 1 sản phẩm")]
    public List<PoItemDto> Items { get; set; } = new();
}