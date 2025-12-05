using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PaintTileERP.Domain.Entities;

/// <summary>
/// Khách hàng (Bao gồm cả khách lẻ, đại lý, thầu thợ).
/// </summary>
[Table("Customers")]
[Index(nameof(PhoneNumber), Name = "IX_Customers_Phone")] // Index tìm kiếm nhanh
[Index(nameof(PhoneNumber), Name = "UQ_Customers_PhoneNumber", IsUnique = true)] // Số điện thoại là duy nhất
public partial class Customer
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string FullName { get; set; } = null!;

    [StringLength(20)]
    [Unicode(false)]
    public string? PhoneNumber { get; set; }

    /// <summary>
    /// Loại khách: 'LE', 'DAI_LY', 'THAU_THO'.
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? CustomerType { get; set; }

    /// <summary>
    /// Mật khẩu đăng nhập Web (Storefront). Null nếu khách không dùng web.
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? PasswordHash { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? TaxCode { get; set; }

    [StringLength(200)]
    public string? Address { get; set; }

    [StringLength(50)]
    public string? Ward { get; set; }

    [StringLength(50)]
    public string? District { get; set; }

    [StringLength(50)]
    public string? City { get; set; }

    /// <summary>
    /// Nợ hiện tại. Dương = Khách nợ Shop. Âm = Shop nợ Khách (trả thừa).
    /// </summary>
    [Column(TypeName = "decimal(18, 2)")]
    public decimal? CurrentDebt { get; set; }

    /// <summary>
    /// Hạn mức nợ tối đa (Credit Limit).
    /// </summary>
    [Column(TypeName = "decimal(18, 2)")]
    public decimal? MaxDebtLimit { get; set; }

    /// <summary>
    /// Điểm tích lũy.
    /// </summary>
    public int? LoyaltyPoints { get; set; }

    /// <summary>
    /// Hạng thành viên: 'BRONZE', 'SILVER', 'GOLD'.
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? MemberLevel { get; set; }

    public bool? IsDeleted { get; set; }

    // --- NAVIGATION PROPERTIES (ĐÃ BỔ SUNG ĐẦY ĐỦ) ---

    [InverseProperty("Customer")]
    public virtual ICollection<CustomerTransaction> CustomerTransactions { get; set; } = new List<CustomerTransaction>();

    [InverseProperty("Customer")]
    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

    // Bổ sung: Liên kết với Báo giá
    [InverseProperty("Customer")]
    public virtual ICollection<Quotation> Quotations { get; set; } = new List<Quotation>();

    // Bổ sung: Liên kết với Phiếu chi (Hoàn tiền/Trả lại tiền thừa)
    [InverseProperty("Customer")]
    public virtual ICollection<PaymentVoucher> PaymentVouchers { get; set; } = new List<PaymentVoucher>();

    // Bổ sung: Lịch sử dùng mã khuyến mãi
    [InverseProperty("Customer")]
    public virtual ICollection<PromotionRedemption> PromotionRedemptions { get; set; } = new List<PromotionRedemption>();
}