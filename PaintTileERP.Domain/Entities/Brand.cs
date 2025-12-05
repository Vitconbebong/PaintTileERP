using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PaintTileERP.Domain.Entities;

/// <summary>
/// Thương hiệu / Nhà sản xuất (Ví dụ: Đồng Tâm, Jotun, Dulux).
/// </summary>
[Table("Brands")]
public partial class Brand
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string BrandName { get; set; } = null!;

    /// <summary>
    /// Xuất xứ (Việt Nam, Thái Lan, Ý...).
    /// </summary>
    [StringLength(100)]
    public string? Origin { get; set; }

    public bool? IsDeleted { get; set; }

    // --- NAVIGATION PROPERTIES ---

    [InverseProperty("Brand")]
    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}