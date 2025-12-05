using PaintTileERP.Application.DTOs.Inventory;

namespace PaintTileERP.Application.Interfaces;

public interface IInventoryService
{
    // Nhập kho
    Task<string> ImportStockAsync(ImportStockRequest request);

    // Xem lô hàng
    Task<List<BatchDto>> GetBatchesByProductAsync(int productId);

    // Giữ hàng (Reservation)
    // Sửa: batchId thành int? để hỗ trợ sản phẩm không lô
    Task ReserveStockAsync(int orderId, int warehouseId, int productId, int? batchId, decimal quantity);
}