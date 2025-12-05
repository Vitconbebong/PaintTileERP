using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PaintTileERP.Domain.Entities;

/// <summary>
/// Số lượng tồn kho chi tiết (Snapshot).
/// Unique Key: Warehouse + Product + Batch.
/// </summary>
[Table("Inventories")]
[Index(nameof(ProductId), nameof(WarehouseId), Name = "IX_Inventories_Lookup")]
[Index(nameof(WarehouseId), nameof(ProductId), nameof(BatchId), Name = "UQ_Inventories_Unique", IsUnique = true)]
public partial class Inventory
{
    [Key]
    public int Id { get; set; }

    public int WarehouseId { get; set; }

    public int ProductId { get; set; }

    public int? BatchId { get; set; }

    /// <summary>
    /// Số lượng tồn. Dùng Decimal(18,6) để hỗ trợ đơn vị nhỏ.
    /// Check Constraint: Quantity >= 0.
    /// </summary>
    [Column(TypeName = "decimal(18, 6)")]
    public decimal? Quantity { get; set; }

    /// <summary>
    /// Optimistic Concurrency Control (Chống ghi đè đồng thời).
    /// </summary>
    [Timestamp]
    public byte[] RowVersion { get; set; } = null!;

    // --- NAVIGATION PROPERTIES ---

    [ForeignKey(nameof(BatchId))]
    [InverseProperty("Inventories")]
    public virtual ProductBatch? Batch { get; set; }

    [ForeignKey(nameof(ProductId))]
    [InverseProperty("Inventories")]
    public virtual Product Product { get; set; } = null!;

    [ForeignKey(nameof(WarehouseId))]
    [InverseProperty("Inventories")]
    public virtual Warehouse Warehouse { get; set; } = null!;
}