using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PaintTileERP.Domain.Entities;

/// <summary>
/// Chụp ảnh giá (Snapshot) tại thời điểm giao dịch.
/// </summary>
[Table("PriceSnapshots")]
public partial class PriceSnapshot
{
    [Key]
    public long Id { get; set; }

    public long OrderDetailId { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? BasePrice { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? Surcharge { get; set; }

    [StringLength(200)]
    public string? AppliedPolicy { get; set; }

    // --- NAVIGATION PROPERTIES ---

    [ForeignKey(nameof(OrderDetailId))]
    public virtual OrderDetail OrderDetail { get; set; } = null!;
}