using System.ComponentModel.DataAnnotations;

namespace PaintTileERP.Application.DTOs.Inventory;

public class ImportItemDto
{
    [Required]
    public int ProductId { get; set; }

    [Required]
    public int UnitId { get; set; }

    public string BatchCode { get; set; } = string.Empty;

    public DateTime? ManufacturingDate { get; set; }

    [Range(0.0001, double.MaxValue, ErrorMessage = "Số lượng nhập phải lớn hơn 0")]
    public decimal Quantity { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "Giá nhập không được âm")]
    public decimal ImportPrice { get; set; }
}

public class ImportStockRequest
{
    [Required(ErrorMessage = "Phải chọn kho nhập")]
    public int WarehouseId { get; set; }

    public int? SupplierId { get; set; }

    public string Note { get; set; } = string.Empty;

    [Range(0, double.MaxValue, ErrorMessage = "Số tiền thanh toán không được âm")]
    public decimal PaidAmount { get; set; } // Logic 1B: Trả ngay

    [MinLength(1, ErrorMessage = "Phiếu nhập phải có ít nhất 1 sản phẩm")]
    public List<ImportItemDto> Items { get; set; } = new();
}