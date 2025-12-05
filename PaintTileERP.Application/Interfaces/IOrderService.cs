using PaintTileERP.Application.DTOs.Order;
using PaintTileERP.Domain.Entities;

namespace PaintTileERP.Application.Interfaces;

public interface IOrderService
{
    // Hàm trả về Order vừa tạo
    Task<Order> CreateOrderAsync(CreateOrderRequest request);
}