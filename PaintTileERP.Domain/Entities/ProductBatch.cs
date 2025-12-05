using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PaintTileERP.Domain.Entities;

/// <summary>
/// Quản lý Lô sản xuất (Batch/Lot).
/// Dùng để theo dõi hạn sử dụng (Sơn) hoặc độ lệch màu (Gạch - Shade/Tone).
/// </summary>
[Table("ProductBatches")]
[Index("ProductId", "BatchCode", Name = "UQ_ProductBatches_Unique", IsUnique = true)]
public partial class ProductBatch
{
    [Key]
    public int Id { get; set; }

    public int ProductId { get; set; }

    /// <summary>Mã lô in trên bao bì.</summary>
    [StringLength(50)]
    public string BatchCode { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime? ManufacturingDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ExpiryDate { get; set; }

    [StringLength(255)]
    public string? Note { get; set; }

    public bool? IsDeleted { get; set; }

    // --- NAVIGATION PROPERTIES ---

    /// <summary>Lịch sử pha màu từ lô này (Nếu là sơn Base).</summary>
    [InverseProperty("BaseBatch")] // Sửa lại tên property điều hướng cho khớp logic
    public virtual ICollection<BatchColoringRecord> BatchColoringRecords { get; set; } = new List<BatchColoringRecord>();

    [InverseProperty("Batch")]
    public virtual ICollection<Inventory> Inventories { get; set; } = new List<Inventory>();

    [ForeignKey("ProductId")]
    [InverseProperty("ProductBatches")]
    public virtual Product Product { get; set; } = null!;

    [InverseProperty("Batch")]
    public virtual ICollection<StockReservation> StockReservations { get; set; } = new List<StockReservation>();
}