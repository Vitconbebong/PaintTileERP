using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PaintTileERP.Domain.Entities;

/// <summary>
/// Bảng quy đổi đơn vị tính.
/// Dùng để chuyển đổi giữa Đơn vị bán (m2) và Đơn vị kho (Hộp).
/// </summary>
[Table("ProductUnitConversions")]
public partial class ProductUnitConversion
{
    [Key]
    public int Id { get; set; }

    public int ProductId { get; set; }

    public int FromUnitId { get; set; }

    public int ToUnitId { get; set; }

    /// <summary>
    /// Hệ số quy đổi (Dùng Decimal 18,6 để chính xác).
    /// </summary>
    [Column(TypeName = "decimal(18, 6)")]
    public decimal ConversionFactor { get; set; }

    public bool? IsBase { get; set; }

    // --- NAVIGATION PROPERTIES ---

    [ForeignKey(nameof(FromUnitId))]
    [InverseProperty("ProductUnitConversionFromUnits")]
    public virtual Unit FromUnit { get; set; } = null!;

    [ForeignKey(nameof(ProductId))]
    [InverseProperty("ProductUnitConversions")]
    public virtual Product Product { get; set; } = null!;

    [ForeignKey(nameof(ToUnitId))]
    [InverseProperty("ProductUnitConversionToUnits")]
    public virtual Unit ToUnit { get; set; } = null!;
}