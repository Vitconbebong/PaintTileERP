using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PaintTileERP.Domain.Entities;

/// <summary>
/// Phiếu chi tiền (Payment Voucher).
/// Dùng khi shop trả tiền cho NCC hoặc hoàn tiền cho khách.
/// </summary>
[Table("PaymentVouchers")]
public partial class PaymentVoucher
{
    [Key]
    public long Id { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? VoucherCode { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? PaymentMethod { get; set; }

    /// <summary>
    /// Số tiền chi. Bắt buộc > 0.
    /// </summary>
    [Column(TypeName = "decimal(18, 2)")]
    public decimal Amount { get; set; }

    /// <summary>
    /// ID tham chiếu (Ví dụ ID Đơn trả hàng).
    /// </summary>
    public long? ReferenceId { get; set; }

    public int? CustomerId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CreatedDate { get; set; }

    [StringLength(50)]
    public string? CreatedBy { get; set; }

    // --- NAVIGATION PROPERTIES ---

    [ForeignKey(nameof(CustomerId))]
    [InverseProperty("PaymentVouchers")]
    public virtual Customer? Customer { get; set; }
}