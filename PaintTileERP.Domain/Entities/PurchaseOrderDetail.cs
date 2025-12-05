using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PaintTileERP.Domain.Entities;

[Table("PurchaseOrderDetails")]
public partial class PurchaseOrderDetail
{
    [Key]
    public long Id { get; set; }

    public int PurchaseOrderId { get; set; } // Bắt buộc int (không null)

    public int ProductId { get; set; } // Bắt buộc int

    public int UnitId { get; set; } // Bắt buộc int

    [Column(TypeName = "decimal(18, 6)")]
    public decimal QuantityOrdered { get; set; }

    /// <summary>Số lượng đã nhập kho thực tế (để theo dõi tiến độ).</summary>
    [Column(TypeName = "decimal(18, 6)")]
    public decimal? QuantityReceived { get; set; }

    /// <summary>Giá nhập dự kiến (Lưu trong DB).</summary>
    [Column(TypeName = "decimal(18, 2)")]
    public decimal? ImportPrice { get; set; }

    /// <summary>
    /// Thuộc tính ảo (NotMapped) để map với Code Service đang dùng tên 'UnitPrice'.
    /// </summary>
    [NotMapped]
    public decimal UnitPrice
    {
        get { return ImportPrice ?? 0; }
        set { ImportPrice = value; }
    }

    // --- NAVIGATION PROPERTIES ---

    [ForeignKey(nameof(PurchaseOrderId))]
    [InverseProperty("Details")] // Phải khớp với tên property trong PurchaseOrder.cs
    public virtual PurchaseOrder PurchaseOrder { get; set; } = null!;

    [ForeignKey(nameof(ProductId))]
    public virtual Product Product { get; set; } = null!;

    [ForeignKey(nameof(UnitId))]
    public virtual Unit Unit { get; set; } = null!;
}