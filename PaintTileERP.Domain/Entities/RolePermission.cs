using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PaintTileERP.Domain.Entities;

[Table("RolePermissions")]
public partial class RolePermission
{
    // Lưu ý: Key được cấu hình trong DbContext.OnModelCreating (Composite Key)
    public int RoleId { get; set; }

    public int PermissionId { get; set; }

    [ForeignKey(nameof(PermissionId))]
    [InverseProperty("RolePermissions")]
    public virtual Permission Permission { get; set; } = null!;

    [ForeignKey(nameof(RoleId))]
    [InverseProperty("RolePermissions")]
    public virtual Role Role { get; set; } = null!;
}