using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PaintTileERP.Domain.Entities;

/// <summary>
/// Danh mục sản phẩm (Gạch, Sơn, Thiết bị...).
/// Quản lý giá, thuộc tính động và đơn vị tính.
/// </summary>
[Table("Products")]
[Index(nameof(ProductName), Name = "IX_Products_ProductName")]
[Index(nameof(Sku), Name = "UQ_Products_SKU", IsUnique = true)]
public partial class Product
{
    [Key]
    public int Id { get; set; }

    /// <summary>
    /// Mã hàng hóa (Unique). Có thể tự sinh hoặc nhập tay.
    /// </summary>
    [Column("SKU")]
    [StringLength(50)]
    [Unicode(false)]
    public string Sku { get; set; } = null!;

    [StringLength(255)]
    public string ProductName { get; set; } = null!;

    public int? CategoryId { get; set; }

    public int? BrandId { get; set; }

    public int BaseUnitId { get; set; }

    /// <summary>Giá nhập (Giá vốn). Cập nhật theo phương pháp WAC hoặc giá mới nhất.</summary>
    [Column(TypeName = "decimal(18, 2)")]
    public decimal? ImportPrice { get; set; }

    /// <summary>Giá bán lẻ niêm yết.</summary>
    [Column(TypeName = "decimal(18, 2)")]
    public decimal? RetailPrice { get; set; }

    /// <summary>Giá bán buôn (Đại lý).</summary>
    [Column(TypeName = "decimal(18, 2)")]
    public decimal? WholesalePrice { get; set; }

    /// <summary>
    /// Thuộc tính động dạng JSON.
    /// VD: [{"Key":"MauSac","Value":"Xanh"}, {"Key":"KichThuoc","Value":"60x60"}]
    /// </summary>
    [Column(TypeName = "nvarchar(max)")]
    public string? AttributesJson { get; set; }

    [StringLength(500)]
    public string? ImageThumbnail { get; set; }

    public bool? IsActive { get; set; }

    /// <summary>Cờ xóa mềm (Soft Delete).</summary>
    public bool? IsDeleted { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CreatedDate { get; set; }

    /// <summary>
    /// Token chống xung đột dữ liệu (Concurrency Check).
    /// </summary>
    [Timestamp]
    public byte[] RowVersion { get; set; } = null!;

    // --- NAVIGATION PROPERTIES ---

    [ForeignKey("BaseUnitId")]
    [InverseProperty("Products")]
    public virtual Unit BaseUnit { get; set; } = null!;

    [ForeignKey("BrandId")]
    [InverseProperty("Products")]
    public virtual Brand? Brand { get; set; }

    [ForeignKey("CategoryId")]
    [InverseProperty("Products")]
    public virtual Category? Category { get; set; }

    [InverseProperty("Product")]
    public virtual ICollection<GoodsReceiptDetail> GoodsReceiptDetails { get; set; } = new List<GoodsReceiptDetail>();

    [InverseProperty("Product")]
    public virtual ICollection<Inventory> Inventories { get; set; } = new List<Inventory>();

    [InverseProperty("Product")]
    public virtual ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();

    [InverseProperty("Product")]
    public virtual ICollection<ProductBatch> ProductBatches { get; set; } = new List<ProductBatch>();

    [InverseProperty("Product")]
    public virtual ICollection<ProductPrice> ProductPrices { get; set; } = new List<ProductPrice>();

    [InverseProperty("Product")]
    public virtual ICollection<ProductUnitConversion> ProductUnitConversions { get; set; } = new List<ProductUnitConversion>();

    [InverseProperty("Product")]
    public virtual ICollection<StockReservation> StockReservations { get; set; } = new List<StockReservation>();

    [InverseProperty("Product")]
    public virtual ICollection<ReturnDetail> ReturnDetails { get; set; } = new List<ReturnDetail>();
}