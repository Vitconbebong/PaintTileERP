using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PaintTileERP.Domain.Entities;

/// <summary>
/// Nhật ký pha màu sơn (Traceability).
/// Lưu trữ chi tiết: Từ thùng Base nào -> Pha ra màu gì -> Số lượng bao nhiêu.
/// </summary>
[Table("BatchColoringRecords")]
public partial class BatchColoringRecord
{
    [Key]
    public long Id { get; set; }

    /// <summary>
    /// ID của Lô sơn gốc (Base) được lấy ra để pha.
    /// </summary>
    public int BaseBatchId { get; set; }

    /// <summary>
    /// Mã màu thành phẩm (Ví dụ: "Xanh Ngọc 1024").
    /// </summary>
    [Required]
    [StringLength(100)]
    public string ColorCode { get; set; } = null!;

    /// <summary>
    /// Công thức pha chi tiết (Lưu JSON các thành phần tinh màu).
    /// </summary>
    [Column(TypeName = "nvarchar(max)")]
    public string? ColorRecipe { get; set; }

    /// <summary>
    /// Số lượng sơn đã pha.
    /// Dùng decimal(18,6) để đảm bảo độ chính xác cao (Lít/Kg).
    /// </summary>
    [Column(TypeName = "decimal(18, 6)")]
    public decimal Quantity { get; set; }

    [StringLength(50)]
    public string? CreatedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CreatedAt { get; set; }

    // --- NAVIGATION PROPERTIES ---

    [ForeignKey(nameof(BaseBatchId))]
    [InverseProperty("BatchColoringRecords")]
    public virtual ProductBatch BaseBatch { get; set; } = null!;
}