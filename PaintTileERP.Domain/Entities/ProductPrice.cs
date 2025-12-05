using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PaintTileERP.Domain.Entities;

/// <summary>
/// Lịch sử giá sản phẩm (Audit Trail cho Giá).
/// </summary>
[Table("ProductPrices")]
[Index(nameof(ProductId), nameof(EffectiveFrom), Name = "IX_ProductPrices_Lookup")]
public partial class ProductPrice
{
    [Key]
    public long Id { get; set; }

    public int ProductId { get; set; }

    /// <summary>
    /// Loại giá: 'IMPORT', 'RETAIL', 'WHOLESALE'.
    /// </summary>
    [Required]
    [StringLength(50)]
    [Unicode(false)]
    public string PriceType { get; set; } = null!;

    [Column(TypeName = "decimal(18, 2)")]
    public decimal Price { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime EffectiveFrom { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? EffectiveTo { get; set; }

    [StringLength(50)]
    public string? CreatedBy { get; set; }

    // --- NAVIGATION PROPERTIES ---

    [ForeignKey(nameof(ProductId))]
    [InverseProperty("ProductPrices")]
    public virtual Product Product { get; set; } = null!;
}