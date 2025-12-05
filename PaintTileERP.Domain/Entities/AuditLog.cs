using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PaintTileERP.Domain.Entities;

/// <summary>
/// Ghi nhật ký hệ thống (System Audit Trail).
/// Theo dõi ai làm gì, vào lúc nào, dữ liệu cũ/mới ra sao.
/// </summary>
[Table("AuditLogs")]
[Index(nameof(TableName), nameof(CreatedDate), Name = "IX_Audit_Table_Date")]
public partial class AuditLog
{
    [Key]
    public long Id { get; set; }

    /// <summary>
    /// ID người thực hiện. Null nếu là tác vụ hệ thống (System/Background Job).
    /// </summary>
    public int? UserId { get; set; }

    [StringLength(200)]
    [Unicode(true)] // Cho phép lưu tiếng Việt nếu cần (Ví dụ: "Đã cập nhật giá")
    public string? Action { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? TableName { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? RecordId { get; set; }

    /// <summary>
    /// Dữ liệu cũ (JSON). Mapped to NVARCHAR(MAX).
    /// </summary>
    [Column(TypeName = "nvarchar(max)")]
    public string? OldValues { get; set; }

    /// <summary>
    /// Dữ liệu mới (JSON). Mapped to NVARCHAR(MAX).
    /// </summary>
    [Column(TypeName = "nvarchar(max)")]
    public string? NewValues { get; set; }

    [Column("IPAddress")]
    [StringLength(50)]
    [Unicode(false)]
    public string? IpAddress { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CreatedDate { get; set; } = DateTime.Now; // Mặc định giờ hiện tại

    // --- NAVIGATION PROPERTIES (QUAN TRỌNG) ---
    // Giúp truy vấn ngược ra tên người dùng từ bảng Users
    [ForeignKey(nameof(UserId))]
    public virtual User? User { get; set; }
}