using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PaintTileERP.Domain.Entities;

[Table("Roles")]
[Index(nameof(RoleName), IsUnique = true)]
public partial class Role
{
    [Key]
    public int Id { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string RoleName { get; set; } = null!;

    [StringLength(200)]
    public string? Description { get; set; }

    // --- NAVIGATION PROPERTIES ---

    [InverseProperty("Role")]
    public virtual ICollection<User> Users { get; set; } = new List<User>();

    // SỬA: Liên kết với bảng trung gian RolePermission (Thay vì Permission trực tiếp)
    [InverseProperty("Role")]
    public virtual ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
}