using System.ComponentModel.DataAnnotations;

namespace PaintTileERP.Application.DTOs.Return;

public class ReturnItemDto
{
    [Required]
    public int ProductId { get; set; }

    [Range(0.0001, double.MaxValue, ErrorMessage = "Số lượng trả phải lớn hơn 0")]
    public decimal Quantity { get; set; }

    public string Reason { get; set; } = "Dư dùng";
}

public class CreateReturnRequest
{
    [Required]
    public int OrderId { get; set; }

    public string Note { get; set; } = string.Empty;

    [Required]
    [MinLength(1, ErrorMessage = "Phiếu trả phải có sản phẩm")]
    public List<ReturnItemDto> Items { get; set; } = new();
}