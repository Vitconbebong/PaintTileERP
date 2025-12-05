using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PaintTileERP.Domain.Entities;

/// <summary>
/// Quản lý Banner quảng cáo trên Website/App.
/// </summary>
[Table("Banners")]
[Index(nameof(Position), nameof(IsActive), Name = "IX_Banners_Position_IsActive")]
public partial class Banner
{
    [Key]
    public int Id { get; set; }

    [StringLength(200)]
    public string? Title { get; set; }

    /// <summary>
    /// Đường dẫn ảnh (URL).
    /// </summary>
    [Column(TypeName = "nvarchar(max)")] // Chuyển sang MAX để thoải mái lưu link dài
    public string? ImageUrl { get; set; }

    /// <summary>
    /// Link điều hướng khi khách click vào banner.
    /// </summary>
    [Column(TypeName = "nvarchar(max)")]
    public string? LinkUrl { get; set; }

    /// <summary>
    /// Vị trí hiển thị (VD: HOME_MAIN, SIDEBAR_LEFT).
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? Position { get; set; }

    /// <summary>
    /// Thứ tự sắp xếp (Số nhỏ hiện trước).
    /// </summary>
    public int? SortOrder { get; set; }

    public bool? IsActive { get; set; }
}