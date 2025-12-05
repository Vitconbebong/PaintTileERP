using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PaintTileERP.Domain.Entities;

/// <summary>
/// Danh sách Quyền hệ thống (Granular Permissions).
/// </summary>
[Table("Permissions")]
[Index(nameof(Code), IsUnique = true)]
public partial class Permission
{
    [Key]
    public int Id { get; set; }

    /// <summary>
    /// Mã quyền (VD: PRODUCT_VIEW).
    /// </summary>
    [Required]
    [StringLength(50)]
    [Unicode(false)]
    public string Code { get; set; } = null!;

    [StringLength(100)]
    public string? Name { get; set; }

    /// <summary>
    /// Nhóm quyền (System, Product, Sales...).
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? GroupType { get; set; }

    // --- NAVIGATION PROPERTIES ---
    // SỬA QUAN TRỌNG: Permission kết nối với RolePermission, KHÔNG kết nối trực tiếp với Role

    [InverseProperty("Permission")]
    public virtual ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
}