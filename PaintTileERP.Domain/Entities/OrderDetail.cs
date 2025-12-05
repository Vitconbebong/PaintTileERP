using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PaintTileERP.Domain.Entities;

[Table("OrderDetails")]
public partial class OrderDetail
{
    [Key]
    public long Id { get; set; }

    public long OrderId { get; set; }

    public int ProductId { get; set; }

    public int? BatchId { get; set; }

    public int UnitId { get; set; }

    /// <summary>Số lượng bán (Decimal 18,6).</summary>
    [Column(TypeName = "decimal(18, 6)")]
    public decimal Quantity { get; set; }

    /// <summary>Giá bán tại thời điểm chốt đơn.</summary>
    [Column(TypeName = "decimal(18, 2)")]
    public decimal UnitPrice { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? Discount { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal TotalLine { get; set; }

    /// <summary>Mã màu pha (Dành cho Sơn).</summary>
    [StringLength(100)]
    public string? ColorCode { get; set; }

    // --- NAVIGATION PROPERTIES ---

    [ForeignKey(nameof(OrderId))]
    [InverseProperty("OrderDetails")]
    public virtual Order Order { get; set; } = null!;

    [ForeignKey(nameof(ProductId))]
    [InverseProperty("OrderDetails")]
    public virtual Product Product { get; set; } = null!;

    [InverseProperty("OrderDetail")]
    public virtual ICollection<PriceSnapshot> PriceSnapshots { get; set; } = new List<PriceSnapshot>();

    [ForeignKey(nameof(UnitId))]
    public virtual Unit Unit { get; set; } = null!;

    [ForeignKey(nameof(BatchId))]
    public virtual ProductBatch? Batch { get; set; }
}