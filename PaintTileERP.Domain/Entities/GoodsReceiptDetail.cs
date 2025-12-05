using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PaintTileERP.Domain.Entities;

/// <summary>
/// Chi tiết phiếu nhập kho.
/// Lưu ý: Cần lưu chính xác giá nhập (ImportPrice) tại thời điểm nhập để tính giá vốn.
/// </summary>
[Table("GoodsReceiptDetails")]
public partial class GoodsReceiptDetail
{
    [Key]
    public int Id { get; set; }

    public int GoodsReceiptId { get; set; }

    public int ProductId { get; set; }

    /// <summary>
    /// Lô hàng (Nếu sản phẩm quản lý theo lô).
    /// </summary>
    public int? BatchId { get; set; }

    public int UnitId { get; set; }

    /// <summary>
    /// Số lượng nhập thực tế.
    /// </summary>
    [Column(TypeName = "decimal(18, 6)")]
    public decimal Quantity { get; set; }

    /// <summary>
    /// Giá vốn tại thời điểm nhập (Dùng để tính WAC).
    /// </summary>
    [Column(TypeName = "decimal(18, 2)")]
    public decimal ImportPrice { get; set; }

    // --- NAVIGATION PROPERTIES ---

    [ForeignKey(nameof(GoodsReceiptId))]
    [InverseProperty("Details")] // Quan trọng: Phải khớp với tên property trong GoodsReceipt.cs
    public virtual GoodsReceipt GoodsReceipt { get; set; } = null!;

    [ForeignKey(nameof(ProductId))]
    [InverseProperty("GoodsReceiptDetails")]
    public virtual Product Product { get; set; } = null!;

    [ForeignKey(nameof(BatchId))]
    public virtual ProductBatch? Batch { get; set; }

    [ForeignKey(nameof(UnitId))]
    public virtual Unit Unit { get; set; } = null!;
}