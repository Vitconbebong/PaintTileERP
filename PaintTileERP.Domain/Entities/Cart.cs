using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PaintTileERP.Domain.Entities;

/// <summary>
/// Giỏ hàng mua sắm Online.
/// Lưu trữ tạm thời các sản phẩm khách chọn trước khi đặt đơn.
/// </summary>
[Table("Carts")]
public partial class Cart
{
    [Key]
    public long Id { get; set; }

    /// <summary>
    /// ID Cookie (Dành cho khách vãng lai chưa đăng nhập).
    /// </summary>
    [StringLength(100)]
    [Unicode(false)]
    public string? CookieId { get; set; }

    /// <summary>
    /// ID Khách hàng (Nếu đã đăng nhập).
    /// </summary>
    public int? CustomerId { get; set; }

    /// <summary>
    /// ID Sản phẩm. Bắt buộc phải có.
    /// </summary>
    public int ProductId { get; set; }

    /// <summary>
    /// Số lượng mua. Dùng decimal(18,6) để hỗ trợ m2 lẻ hoặc sơn.
    /// </summary>
    [Column(TypeName = "decimal(18, 6)")]
    public decimal? Quantity { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CreatedDate { get; set; }

    // --- NAVIGATION PROPERTIES ---

    [ForeignKey(nameof(ProductId))]
    public virtual Product Product { get; set; } = null!;
}