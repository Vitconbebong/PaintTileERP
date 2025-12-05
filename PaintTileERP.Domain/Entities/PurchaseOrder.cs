using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PaintTileERP.Domain.Entities;

/// <summary>
/// Đơn đặt hàng mua (Purchase Order).
/// Gửi cho Nhà cung cấp để đặt hàng trước khi nhập kho.
/// </summary>
[Table("PurchaseOrders")]
[Index(nameof(PoCode), IsUnique = true)]
public partial class PurchaseOrder
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(20)]
    [Unicode(false)]
    public string PoCode { get; set; } = null!;

    public int? SupplierId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? OrderDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ExpectedDate { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? Status { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? TotalAmount { get; set; }

    [StringLength(500)]
    public string? Note { get; set; }

    public bool? IsDeleted { get; set; }

    // --- NAVIGATION PROPERTIES ---

    [ForeignKey(nameof(SupplierId))]
    [InverseProperty("PurchaseOrders")]
    public virtual Supplier? Supplier { get; set; }

    /// <summary>Danh sách chi tiết hàng đặt.</summary>
    [InverseProperty("PurchaseOrder")]
    public virtual ICollection<PurchaseOrderDetail> Details { get; set; } = new List<PurchaseOrderDetail>();

    /// <summary>Các phiếu nhập kho thực tế liên quan đến PO này.</summary>
    [InverseProperty("PurchaseOrder")]
    public virtual ICollection<GoodsReceipt> GoodsReceipts { get; set; } = new List<GoodsReceipt>();
}