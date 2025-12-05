using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PaintTileERP.Domain.Entities;

[Table("StockReservations")]
[Index(nameof(ExpiresAt), Name = "IX_StockReservations_Expire")]
public partial class StockReservation
{
    [Key]
    public long Id { get; set; }

    public long OrderId { get; set; }

    public int WarehouseId { get; set; }

    public int ProductId { get; set; }

    public int? BatchId { get; set; }

    [Column(TypeName = "decimal(18, 6)")]
    public decimal Quantity { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ReservedAt { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ExpiresAt { get; set; }

    [ForeignKey("BatchId")]
    [InverseProperty("StockReservations")]
    public virtual ProductBatch? Batch { get; set; }

    [ForeignKey("ProductId")]
    [InverseProperty("StockReservations")]
    public virtual Product Product { get; set; } = null!;

    [ForeignKey("WarehouseId")]
    [InverseProperty("StockReservations")]
    public virtual Warehouse Warehouse { get; set; } = null!;
}