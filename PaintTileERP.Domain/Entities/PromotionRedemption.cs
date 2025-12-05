using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PaintTileERP.Domain.Entities;

[Table("PromotionRedemptions")]
public partial class PromotionRedemption
{
    [Key]
    public long Id { get; set; }

    public int PromotionId { get; set; } // Sửa thành int (bắt buộc)

    public int? CustomerId { get; set; }

    public long? OrderId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? RedeemedAt { get; set; }

    [ForeignKey(nameof(PromotionId))]
    [InverseProperty("PromotionRedemptions")]
    public virtual Promotion Promotion { get; set; } = null!; // Sửa thành Not Null

    [ForeignKey(nameof(CustomerId))]
    [InverseProperty("PromotionRedemptions")]
    public virtual Customer? Customer { get; set; }
}