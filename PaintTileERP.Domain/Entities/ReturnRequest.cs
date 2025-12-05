using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PaintTileERP.Domain.Entities;

[Table("ReturnRequests")]
public partial class ReturnRequest
{
    [Key]
    public int Id { get; set; }

    public long? OrderId { get; set; }

    [StringLength(255)]
    public string? Reason { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? Status { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? RefundAmount { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CreatedDate { get; set; }

    // --- NAVIGATION PROPERTIES ---

    [ForeignKey(nameof(OrderId))]
    [InverseProperty("ReturnRequests")]
    public virtual Order? Order { get; set; }

    [InverseProperty("ReturnRequest")]
    public virtual ICollection<ReturnDetail> ReturnDetails { get; set; } = new List<ReturnDetail>();
}