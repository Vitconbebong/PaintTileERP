using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PaintTileERP.Domain.Entities;

[Table("Quotations")]
[Index(nameof(QuotationCode), IsUnique = true)]
public partial class Quotation
{
    [Key]
    public long Id { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? QuotationCode { get; set; }

    public int? CustomerId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ValidUntil { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? TotalAmount { get; set; }

    [Column(TypeName = "nvarchar(max)")] // Explicit Type
    public string? Note { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? Status { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CreatedDate { get; set; }

    // --- NAVIGATION PROPERTIES ---

    [ForeignKey(nameof(CustomerId))]
    [InverseProperty("Quotations")]
    public virtual Customer? Customer { get; set; } // Thêm liên kết Customer

    [InverseProperty("Quotation")]
    public virtual ICollection<QuotationDetail> QuotationDetails { get; set; } = new List<QuotationDetail>();
}