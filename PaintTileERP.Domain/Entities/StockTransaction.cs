using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PaintTileERP.Domain.Entities;

[Table("StockTransactions")]
public partial class StockTransaction
{
    [Key]
    public long Id { get; set; }

    public int ProductId { get; set; }

    public int WarehouseId { get; set; }

    public int? BatchId { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? TransactionType { get; set; }

    [Column(TypeName = "decimal(18, 6)")]
    public decimal Quantity { get; set; } // Sửa thành decimal (not null)

    [StringLength(50)]
    public string? ReferenceDoc { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? TransactionDate { get; set; }

    [StringLength(50)]
    public string? UserCreated { get; set; }

    // --- NAVIGATION PROPERTIES (BỔ SUNG) ---

    [ForeignKey(nameof(ProductId))]
    public virtual Product Product { get; set; } = null!;

    [ForeignKey(nameof(WarehouseId))]
    public virtual Warehouse Warehouse { get; set; } = null!;

    [ForeignKey(nameof(BatchId))]
    public virtual ProductBatch? Batch { get; set; }
}