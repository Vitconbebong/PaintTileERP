using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PaintTileERP.Domain.Entities;

/// <summary>
/// Lịch sử giao dịch tài chính của Khách hàng.
/// Dùng để đối soát công nợ chi tiết (Sao kê).
/// </summary>
[Table("CustomerTransactions")]
public partial class CustomerTransaction
{
    [Key]
    public long Id { get; set; }

    public int CustomerId { get; set; }

    /// <summary>
    /// Loại giao dịch: 'INVOICE' (Mua nợ), 'PAYMENT' (Trả tiền), 'RETURN_REFUND' (Trả hàng trừ tiền).
    /// </summary>
    [Required]
    [StringLength(20)]
    [Unicode(false)]
    public string TransactionType { get; set; } = null!;

    /// <summary>
    /// ID tham chiếu tới OrderId, VoucherId hoặc ReturnRequestId.
    /// </summary>
    public long? ReferenceId { get; set; }

    /// <summary>
    /// Số tiền phát sinh.
    /// Dương (+): Tăng nợ (Mua hàng).
    /// Âm (-): Giảm nợ (Trả tiền, Trả hàng).
    /// </summary>
    [Column(TypeName = "decimal(18, 2)")]
    public decimal Amount { get; set; }

    /// <summary>
    /// Dư nợ sau giao dịch (Running Balance).
    /// </summary>
    [Column(TypeName = "decimal(18, 2)")]
    public decimal? BalanceAfter { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CreatedDate { get; set; }

    [StringLength(50)]
    public string? CreatedBy { get; set; }

    // --- NAVIGATION PROPERTIES ---

    [ForeignKey(nameof(CustomerId))]
    [InverseProperty("CustomerTransactions")]
    public virtual Customer Customer { get; set; } = null!;
}