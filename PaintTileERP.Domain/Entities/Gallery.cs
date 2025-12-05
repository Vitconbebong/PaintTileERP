using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PaintTileERP.Domain.Entities;

/// <summary>
/// Thư viện ảnh (Showroom ảo, Dự án mẫu).
/// </summary>
[Table("Galleries")]
public partial class Gallery
{
    [Key]
    public int Id { get; set; }

    [StringLength(200)]
    public string? Title { get; set; }

    [StringLength(500)]
    public string? Description { get; set; }

    /// <summary>
    /// Danh sách URL ảnh (Lưu dạng JSON Array).
    /// VD: ["/img/gach1.jpg", "/img/gach2.jpg"]
    /// </summary>
    [Column(TypeName = "nvarchar(max)")]
    public string? ImageUrls { get; set; }
}