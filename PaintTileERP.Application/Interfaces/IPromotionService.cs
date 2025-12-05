using PaintTileERP.Application.DTOs.Promotion;
using PaintTileERP.Domain.Entities;

namespace PaintTileERP.Application.Interfaces;

public interface IPromotionService
{
    // Admin: Tạo chương trình
    Task<Promotion> CreatePromotionAsync(CreatePromotionRequest request);

    // Client: Kiểm tra và tính toán khuyến mãi cho giỏ hàng
    Task<PromotionResultDto> CalculatePromotionAsync(CartForPromotionDto cart);

    // Client: Ghi nhận đã dùng khuyến mãi (khi chốt đơn)
    Task RecordRedemptionAsync(int promotionId, int customerId, int orderId);
}