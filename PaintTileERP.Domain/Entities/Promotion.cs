using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PaintTileERP.Domain.Entities;

[Table("Promotions")]
public partial class Promotion
{
    [Key]
    public int Id { get; set; }

    [StringLength(200)]
    public string? PromoName { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? PromoCode { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? DiscountType { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? DiscountValue { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? StartDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? EndDate { get; set; }

    public bool? IsActive { get; set; }

    [InverseProperty("Promotion")]
    public virtual ICollection<PromotionCondition> PromotionConditions { get; set; } = new List<PromotionCondition>();

    [InverseProperty("Promotion")]
    public virtual ICollection<PromotionRedemption> PromotionRedemptions { get; set; } = new List<PromotionRedemption>();
}