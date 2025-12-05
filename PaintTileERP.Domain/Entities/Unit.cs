using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PaintTileERP.Domain.Entities;

[Table("Units")]
public partial class Unit
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(50)]
    public string UnitName { get; set; } = null!;

    [StringLength(255)]
    public string? Description { get; set; }

    public bool? IsDeleted { get; set; }

    // --- NAVIGATION PROPERTIES ---

    [InverseProperty("Unit")]
    public virtual ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();

    [InverseProperty("FromUnit")]
    public virtual ICollection<ProductUnitConversion> ProductUnitConversionFromUnits { get; set; } = new List<ProductUnitConversion>();

    [InverseProperty("ToUnit")]
    public virtual ICollection<ProductUnitConversion> ProductUnitConversionToUnits { get; set; } = new List<ProductUnitConversion>();

    [InverseProperty("BaseUnit")]
    public virtual ICollection<Product> Products { get; set; } = new List<Product>();

    // Bổ sung liên kết với Purchase/GoodsReceipt để tránh lỗi navigation
    [InverseProperty("Unit")]
    public virtual ICollection<PurchaseOrderDetail> PurchaseOrderDetails { get; set; } = new List<PurchaseOrderDetail>();

    [InverseProperty("Unit")]
    public virtual ICollection<GoodsReceiptDetail> GoodsReceiptDetails { get; set; } = new List<GoodsReceiptDetail>();
}