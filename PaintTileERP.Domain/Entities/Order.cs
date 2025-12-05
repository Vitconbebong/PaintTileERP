using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PaintTileERP.Domain.Entities;

/// <summary>
/// Đơn hàng bán ra (Sales Order).
/// Chứa thông tin tổng quan, khách hàng, tổng tiền và trạng thái thanh toán.
/// </summary>
[Table("Orders")]
[Index(nameof(OrderDate), Name = "IX_Orders_Date")]
[Index(nameof(OrderCode), IsUnique = true)]
public partial class Order
{
    [Key]
    public long Id { get; set; }

    [Required]
    [StringLength(50)]
    [Unicode(false)]
    public string OrderCode { get; set; } = null!;

    public int CustomerId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? OrderDate { get; set; }

    // --- CÁC CỘT TIỀN TỆ (DECIMAL 18,2) ---

    [Column(TypeName = "decimal(18, 2)")]
    public decimal SubTotal { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? DiscountAmount { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? TaxAmount { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal TotalAmount { get; set; }

    /// <summary>Số tiền khách đã trả (Deposit/Payment).</summary>
    [Column(TypeName = "decimal(18, 2)")]
    public decimal? PaidAmount { get; set; }

    /// <summary>Số tiền còn nợ (Total - Paid).</summary>
    [Column(TypeName = "decimal(18, 2)")]
    public decimal? RemainingAmount { get; set; }

    // ---------------------------------------

    /// <summary>0: Chưa TT, 1: Một phần, 2: Đủ.</summary>
    public int? PaymentStatus { get; set; }

    /// <summary>0: Mới, 1: Đã xác nhận, 2: Đang giao, 3: Hoàn thành, -1: Hủy.</summary>
    public int? OrderStatus { get; set; }

    [StringLength(500)]
    public string? Note { get; set; }

    public bool? IsDeleted { get; set; }

    /// <summary>Concurrency Check (Chống ghi đè đồng thời).</summary>
    [Timestamp]
    public byte[] RowVersion { get; set; } = null!;

    // --- NAVIGATION PROPERTIES ---

    [ForeignKey(nameof(CustomerId))]
    [InverseProperty("Orders")]
    public virtual Customer Customer { get; set; } = null!;

    [InverseProperty("Order")]
    public virtual ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();

    [InverseProperty("Order")]
    public virtual ICollection<ReturnRequest> ReturnRequests { get; set; } = new List<ReturnRequest>();
}