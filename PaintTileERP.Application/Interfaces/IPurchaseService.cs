using PaintTileERP.Application.DTOs.Purchase;
using PaintTileERP.Domain.Entities;

namespace PaintTileERP.Application.Interfaces;

public interface IPurchaseService
{
    Task<PurchaseOrder> CreatePoAsync(CreatePoRequest request);
    Task<string> ReceiveGoodsAsync(ReceiveGoodsRequest request); // Trả về mã phiếu nhập
}