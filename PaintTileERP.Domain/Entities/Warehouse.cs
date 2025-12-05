using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PaintTileERP.Domain.Entities;

[Table("Warehouses")]
public partial class Warehouse
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string WarehouseName { get; set; } = null!;

    [StringLength(255)]
    public string? Address { get; set; }

    public bool? IsDeleted { get; set; }

    [InverseProperty("Warehouse")]
    public virtual ICollection<GoodsReceipt> GoodsReceipts { get; set; } = new List<GoodsReceipt>();

    [InverseProperty("Warehouse")]
    public virtual ICollection<Inventory> Inventories { get; set; } = new List<Inventory>();

    [InverseProperty("Warehouse")]
    public virtual ICollection<StockReservation> StockReservations { get; set; } = new List<StockReservation>();
}