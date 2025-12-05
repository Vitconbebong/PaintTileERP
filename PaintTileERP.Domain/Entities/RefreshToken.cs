using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PaintTileERP.Domain.Entities;

[Table("RefreshTokens")]
public partial class RefreshToken
{
    [Key]
    public long Id { get; set; }

    public int UserId { get; set; }

    [StringLength(500)]
    public string Token { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime ExpiresAt { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CreatedAt { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? RevokedAt { get; set; }

    [StringLength(50)]
    public string? CreatedByIp { get; set; }

    [ForeignKey(nameof(UserId))]
    [InverseProperty("RefreshTokens")]
    public virtual User User { get; set; } = null!;
}