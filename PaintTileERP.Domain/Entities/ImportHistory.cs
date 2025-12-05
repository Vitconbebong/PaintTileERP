using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PaintTileERP.Domain.Entities;

/// <summary>
/// Lịch sử nhập liệu từ Excel (Bulk Import).
/// </summary>
[Table("ImportHistory")]
public partial class ImportHistory
{
    [Key]
    public int Id { get; set; }

    [StringLength(255)]
    public string? FileName { get; set; }

    /// <summary>
    /// Loại dữ liệu nhập: 'PRODUCT', 'CUSTOMER', 'INVENTORY'.
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? ImportType { get; set; }

    public int? TotalRows { get; set; }

    public int? SuccessRows { get; set; }

    /// <summary>
    /// Log chi tiết lỗi (JSON hoặc Text dài).
    /// </summary>
    [Column(TypeName = "nvarchar(max)")]
    public string? ErrorLog { get; set; }

    [StringLength(50)]
    public string? UploadedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? UploadedTime { get; set; }
}