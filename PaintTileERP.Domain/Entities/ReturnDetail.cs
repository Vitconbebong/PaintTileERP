using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PaintTileERP.Domain.Entities;

[Table("ReturnDetails")]
public partial class ReturnDetail
{
    [Key]
    public long Id { get; set; }

    public int ReturnRequestId { get; set; }

    public int ProductId { get; set; }

    [Column(TypeName = "decimal(18, 6)")]
    public decimal Quantity { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? RefundAmount { get; set; }

    // --- NAVIGATION PROPERTIES ---

    [ForeignKey(nameof(ReturnRequestId))]
    [InverseProperty("ReturnDetails")]
    public virtual ReturnRequest ReturnRequest { get; set; } = null!;

    [ForeignKey(nameof(ProductId))]
    [InverseProperty("ReturnDetails")]
    public virtual Product Product { get; set; } = null!;
}