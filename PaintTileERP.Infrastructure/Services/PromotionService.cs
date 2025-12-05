using Microsoft.EntityFrameworkCore;
using PaintTileERP.Application.DTOs.Promotion;
using PaintTileERP.Application.Interfaces;
using PaintTileERP.Domain.Entities;
using PaintTileERP.Infrastructure.Persistence;

namespace PaintTileERP.Infrastructure.Services;

public class PromotionService : IPromotionService
{
    private readonly PaintTileDbContext _context;

    public PromotionService(PaintTileDbContext context)
    {
        _context = context;
    }

    public async Task<Promotion> CreatePromotionAsync(CreatePromotionRequest request)
    {
        var promo = new Promotion
        {
            PromoName = request.PromoName,
            PromoCode = request.PromoCode, // Có thể null
            DiscountType = request.DiscountType,
            DiscountValue = request.DiscountValue,
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            IsActive = true
        };

        foreach (var cond in request.Conditions)
        {
            _context.PromotionConditions.Add(new PromotionCondition
            {
                Promotion = promo, // EF tự link
                ConditionType = cond.ConditionType,
                ConditionValue = cond.ConditionValue
            });
        }

        _context.Promotions.Add(promo);
        await _context.SaveChangesAsync();
        return promo;
    }

    // --- RULE ENGINE: TÍNH TOÁN KHUYẾN MÃI ---
    public async Task<PromotionResultDto> CalculatePromotionAsync(CartForPromotionDto cart)
    {
        var now = DateTime.Now;

        // 1. Lấy tất cả KM đang chạy
        var activePromos = await _context.Promotions
            .Include(p => p.PromotionConditions)
            .Where(p => p.IsActive == true && p.StartDate <= now && p.EndDate >= now)
            .ToListAsync();

        Promotion? bestMatch = null;
        decimal maxDiscount = 0;

        // 2. Logic Option C: Nếu có Coupon -> Ưu tiên Coupon
        if (!string.IsNullOrEmpty(cart.CouponCode))
        {
            var couponPromo = activePromos.FirstOrDefault(p => p.PromoCode == cart.CouponCode);
            if (couponPromo == null)
                return new PromotionResultDto { IsApplied = false, Message = "Mã giảm giá không hợp lệ hoặc đã hết hạn" };

            if (CheckConditions(couponPromo, cart))
            {
                bestMatch = couponPromo;
                maxDiscount = CalculateDiscount(couponPromo, cart.TotalAmount);
            }
            else
            {
                return new PromotionResultDto { IsApplied = false, Message = "Đơn hàng chưa đủ điều kiện áp dụng mã này" };
            }
        }
        else
        {
            // 3. Nếu không có Coupon -> Quét các KM tự động (Tier, Flash Sale...)
            // Tìm cái nào giảm nhiều nhất (Best Offer)
            var autoPromos = activePromos.Where(p => string.IsNullOrEmpty(p.PromoCode));

            foreach (var promo in autoPromos)
            {
                if (CheckConditions(promo, cart))
                {
                    decimal discount = CalculateDiscount(promo, cart.TotalAmount);
                    if (discount > maxDiscount)
                    {
                        maxDiscount = discount;
                        bestMatch = promo;
                    }
                }
            }
        }

        if (bestMatch != null)
        {
            return new PromotionResultDto
            {
                IsApplied = true,
                PromotionId = bestMatch.Id,
                PromoName = bestMatch.PromoName ?? "",
                DiscountAmount = maxDiscount,
                Message = "Áp dụng thành công"
            };
        }

        return new PromotionResultDto { IsApplied = false, Message = "Không có khuyến mãi phù hợp" };
    }

    // Hàm con: Kiểm tra các điều kiện
    private bool CheckConditions(Promotion promo, CartForPromotionDto cart)
    {
        // Nếu không có điều kiện gì -> auto pass
        if (promo.PromotionConditions == null || !promo.PromotionConditions.Any()) return true;

        foreach (var cond in promo.PromotionConditions)
        {
            // Rule 1: Tổng tiền tối thiểu (MIN_ORDER_VALUE)
            if (cond.ConditionType == "MIN_ORDER_VALUE")
            {
                if (decimal.TryParse(cond.ConditionValue, out decimal minVal))
                {
                    if (cart.TotalAmount < minVal) return false;
                }
            }

            // Rule 2: Số lượng tối thiểu của 1 sản phẩm (MIN_QUANTITY_PRODUCT) -> Dùng cho Tier Discount
            // Value format: "ProductId:Quantity" (Ví dụ: "10:50" -> Mua SP ID 10 số lượng >= 50)
            if (cond.ConditionType == "MIN_QUANTITY_PRODUCT")
            {
                var parts = cond.ConditionValue.Split(':');
                if (parts.Length == 2 && int.TryParse(parts[0], out int pid) && decimal.TryParse(parts[1], out decimal minQty))
                {
                    var item = cart.Items.FirstOrDefault(i => i.ProductId == pid);
                    if (item == null || item.Quantity < minQty) return false;
                }
            }

            // (Có thể mở rộng thêm Rule: CATEGORY_MATCH, BRAND_MATCH...)
        }
        return true;
    }

    // Hàm con: Tính tiền giảm
    private decimal CalculateDiscount(Promotion promo, decimal totalAmount)
    {
        if (promo.DiscountType == "PERCENT")
        {
            return totalAmount * (promo.DiscountValue ?? 0) / 100;
        }
        else // FIXED
        {
            return promo.DiscountValue ?? 0;
        }
    }

    public async Task RecordRedemptionAsync(int promotionId, int customerId, int orderId)
    {
        _context.PromotionRedemptions.Add(new PromotionRedemption
        {
            PromotionId = promotionId,
            CustomerId = customerId,
            OrderId = orderId,
            RedeemedAt = DateTime.Now
        });
        await _context.SaveChangesAsync();
    }
}