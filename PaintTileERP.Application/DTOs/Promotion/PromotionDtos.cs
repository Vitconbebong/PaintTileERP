using System.ComponentModel.DataAnnotations;

namespace PaintTileERP.Application.DTOs.Promotion;

public class CartForPromotionDto
{
    public int CustomerId { get; set; }
    public decimal TotalAmount { get; set; }
    public List<CartItemForPromoDto> Items { get; set; } = new();
    public string? CouponCode { get; set; }
}

public class CartItemForPromoDto
{
    public int ProductId { get; set; }
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public int CategoryId { get; set; }
}

public class PromotionResultDto
{
    public bool IsApplied { get; set; }
    public int PromotionId { get; set; }
    public string PromoName { get; set; } = string.Empty;
    public decimal DiscountAmount { get; set; }
    public string Message { get; set; } = string.Empty;
}

public class CreatePromotionRequest
{
    [Required(ErrorMessage = "Tên chương trình bắt buộc")]
    public string PromoName { get; set; } = string.Empty;

    public string? PromoCode { get; set; }

    public string DiscountType { get; set; } = "PERCENT";

    [Range(0, double.MaxValue)]
    public decimal DiscountValue { get; set; }

    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }

    public List<PromotionConditionDto> Conditions { get; set; } = new();
}

public class PromotionConditionDto
{
    public string ConditionType { get; set; } = string.Empty;
    public string ConditionValue { get; set; } = string.Empty;
}