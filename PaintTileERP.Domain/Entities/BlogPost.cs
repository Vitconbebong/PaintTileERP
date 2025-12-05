using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PaintTileERP.Domain.Entities;

/// <summary>
/// Bài viết tin tức, kiến thức sơn/gạch (Blog).
/// Phục vụ SEO và Marketing.
/// </summary>
[Table("BlogPosts")]
public partial class BlogPost
{
    [Key]
    public int Id { get; set; }

    /// <summary>
    /// Tiêu đề bài viết. Bắt buộc nhập.
    /// </summary>
    [Required]
    [StringLength(255)]
    public string Title { get; set; } = null!;

    /// <summary>
    /// URL thân thiện (VD: cach-chon-gach-dep).
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? Slug { get; set; }

    /// <summary>
    /// Mô tả ngắn (Sapo) hiển thị ở danh sách tin.
    /// </summary>
    [StringLength(500)]
    public string? Summary { get; set; }

    /// <summary>
    /// Nội dung chi tiết (HTML). Lưu trữ lớn.
    /// </summary>
    [Column(TypeName = "nvarchar(max)")]
    public string? Content { get; set; }

    [StringLength(500)]
    public string? Thumbnail { get; set; }

    public bool? IsPublished { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? PublishedDate { get; set; }
}