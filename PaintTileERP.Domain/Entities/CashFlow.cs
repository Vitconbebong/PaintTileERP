using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PaintTileERP.Domain.Entities;

/// <summary>
/// Sổ quỹ (Dòng tiền). Lưu trữ mọi giao dịch Thu/Chi.
/// </summary>
[Table("CashFlows")]
public partial class CashFlow
{
    [Key]
    public long Id { get; set; }

    /// <summary>
    /// Mã phiếu (PT-..., PC-...).
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? VoucherCode { get; set; }

    /// <summary>
    /// Loại giao dịch: 'IN' (Thu), 'OUT' (Chi).
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string? TransactionType { get; set; }

    /// <summary>
    /// Hạng mục: 'BAN_HANG', 'NHAP_HANG', 'DIEN_NUOC', 'TRA_NO'.
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? Category { get; set; }

    /// <summary>
    /// Số tiền giao dịch. Luôn dương (>0).
    /// </summary>
    [Column(TypeName = "decimal(18, 2)")]
    public decimal Amount { get; set; }

    /// <summary>
    /// Phương thức: 'CASH', 'BANK_TRANSFER', 'QR'.
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? PaymentMethod { get; set; }

    /// <summary>
    /// ID tham chiếu (Ví dụ ID Đơn hàng hoặc ID Phiếu nhập).
    /// </summary>
    public long? ReferenceId { get; set; }

    [StringLength(500)]
    public string? Description { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? TransactionDate { get; set; }
}