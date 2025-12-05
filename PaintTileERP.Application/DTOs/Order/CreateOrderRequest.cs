using System.ComponentModel.DataAnnotations;

namespace PaintTileERP.Application.DTOs.Order;

public class OrderItemDto
{
    [Required]
    public int ProductId { get; set; }

    [Required]
    public int UnitId { get; set; } // Đơn vị khách chọn

    public int? BatchId { get; set; } // Lô hàng

    [Range(0.0001, double.MaxValue, ErrorMessage = "Số lượng phải lớn hơn 0")]
    public decimal Quantity { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "Đơn giá không được âm")]
    public decimal UnitPrice { get; set; }

    [Range(0, double.MaxValue)]
    public decimal Discount { get; set; }

    public string? ColorCode { get; set; } // Mã màu (Cho sơn)
}

public class CreateOrderRequest
{
    [Required]
    public int CustomerId { get; set; }

    public string? Note { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "Số tiền trả trước không được âm")]
    public decimal PaidAmount { get; set; }

    [Required(ErrorMessage = "Phải chọn kho xuất hàng")]
    public int WarehouseId { get; set; }

    public bool IgnoreCreditLimit { get; set; } = false;

    [Required]
    [MinLength(1, ErrorMessage = "Đơn hàng phải có ít nhất 1 sản phẩm")]
    public List<OrderItemDto> Items { get; set; } = new();
}