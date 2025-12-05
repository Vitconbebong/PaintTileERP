using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PaintTileERP.Domain.Entities;

/// <summary>
/// Phiếu nhập kho (Goods Receipt).
/// Được tạo ra khi nhập hàng từ Nhà cung cấp (dựa trên PO) hoặc nhập khác.
/// </summary>
[Table("GoodsReceipts")]
[Index(nameof(GrCode), IsUnique = true)] // Index Unique cho Mã phiếu
public partial class GoodsReceipt
{
    [Key]
    public int Id { get; set; }

    /// <summary>
    /// Mã phiếu nhập (VD: GR-20231201-001).
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? GrCode { get; set; }

    /// <summary>
    /// ID Đơn đặt hàng gốc (nếu có).
    /// </summary>
    public int? PurchaseOrderId { get; set; }

    public int? WarehouseId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ReceivedDate { get; set; }

    [StringLength(500)]
    public string? Note { get; set; }

    [StringLength(50)]
    public string? CreatedBy { get; set; }

    // --- NAVIGATION PROPERTIES ---

    [InverseProperty("GoodsReceipt")]
    public virtual ICollection<GoodsReceiptDetail> Details { get; set; } = new List<GoodsReceiptDetail>();

    [ForeignKey(nameof(PurchaseOrderId))]
    [InverseProperty("GoodsReceipts")]
    public virtual PurchaseOrder? PurchaseOrder { get; set; }

    [ForeignKey(nameof(WarehouseId))]
    [InverseProperty("GoodsReceipts")]
    public virtual Warehouse? Warehouse { get; set; }
}