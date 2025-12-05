using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PaintTileERP.Domain.Entities;

[Table("QuotationDetails")]
public partial class QuotationDetail
{
    [Key]
    public long Id { get; set; }

    public long QuotationId { get; set; }

    public int ProductId { get; set; }

    public int UnitId { get; set; }

    [Column(TypeName = "decimal(18, 6)")]
    public decimal Quantity { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal UnitPrice { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal TotalLine { get; set; }

    // --- NAVIGATION PROPERTIES ---

    [ForeignKey(nameof(QuotationId))]
    [InverseProperty("QuotationDetails")]
    public virtual Quotation Quotation { get; set; } = null!;

    [ForeignKey(nameof(ProductId))]
    public virtual Product Product { get; set; } = null!;

    [ForeignKey(nameof(UnitId))]
    public virtual Unit Unit { get; set; } = null!;
}