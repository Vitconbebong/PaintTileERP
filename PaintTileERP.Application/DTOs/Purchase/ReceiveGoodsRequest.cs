using System.ComponentModel.DataAnnotations;

namespace PaintTileERP.Application.DTOs.Purchase;

public class ReceiveGoodsRequest
{
    [Required]
    public int PurchaseOrderId { get; set; }

    [Required(ErrorMessage = "Phải chọn kho nhập")]
    public int WarehouseId { get; set; }

    public string Note { get; set; } = string.Empty;
}