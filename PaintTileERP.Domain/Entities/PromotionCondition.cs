using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PaintTileERP.Domain.Entities;

[Table("PromotionConditions")]
public partial class PromotionCondition
{
    [Key]
    public int Id { get; set; }

    public int? PromotionId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ConditionType { get; set; }

    [StringLength(200)]
    public string? ConditionValue { get; set; }

    [ForeignKey(nameof(PromotionId))]
    [InverseProperty("PromotionConditions")]
    public virtual Promotion? Promotion { get; set; }
}