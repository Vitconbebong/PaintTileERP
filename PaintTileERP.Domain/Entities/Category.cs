using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PaintTileERP.Domain.Entities;

/// <summary>
/// Danh mục sản phẩm (Cấu trúc cây đệ quy).
/// Ví dụ: Vật liệu xây dựng (Cha) -> Gạch ốp lát (Con) -> Gạch 60x60 (Cháu).
/// </summary>
[Table("Categories")]
public partial class Category
{
    [Key]
    public int Id { get; set; }

    /// <summary>
    /// ID danh mục cha. Null nếu là danh mục gốc.
    /// </summary>
    public int? ParentId { get; set; }

    [Required]
    [StringLength(100)]
    public string CategoryName { get; set; } = null!;

    /// <summary>
    /// URL thân thiện SEO (VD: gach-lat-nen).
    /// </summary>
    [StringLength(100)]
    [Unicode(false)]
    public string? Slug { get; set; }

    public bool? IsDeleted { get; set; }

    // --- NAVIGATION PROPERTIES ---

    [ForeignKey(nameof(ParentId))]
    [InverseProperty(nameof(Category.InverseParent))]
    public virtual Category? Parent { get; set; }

    [InverseProperty(nameof(Category.Parent))]
    public virtual ICollection<Category> InverseParent { get; set; } = new List<Category>();

    [InverseProperty("Category")]
    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}