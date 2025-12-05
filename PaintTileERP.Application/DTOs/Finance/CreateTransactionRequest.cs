using System.ComponentModel.DataAnnotations;

namespace PaintTileERP.Application.DTOs.Finance;

public class CreateTransactionRequest
{
    [Required]
    [RegularExpression("IN|OUT", ErrorMessage = "Loại giao dịch phải là IN (Thu) hoặc OUT (Chi)")]
    public string Type { get; set; } = "IN";

    [Required]
    public string Category { get; set; } = "THU_NO";

    [Range(0.01, double.MaxValue, ErrorMessage = "Số tiền phải lớn hơn 0")]
    public decimal Amount { get; set; }

    public string PaymentMethod { get; set; } = "CASH"; // CASH, BANK
    public string Description { get; set; } = string.Empty;

    public int? CustomerId { get; set; } // Bắt buộc nếu là Thu nợ khách
    public int? SupplierId { get; set; } // Bắt buộc nếu là Trả nợ NCC

    public bool IsFifoAllocation { get; set; } = true;
}