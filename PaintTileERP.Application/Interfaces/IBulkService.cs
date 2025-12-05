using PaintTileERP.Application.DTOs.Bulk;

namespace PaintTileERP.Application.Interfaces;

public interface IBulkService
{
    Task<int> BulkDeleteProductsAsync(List<int> ids);
    Task<int> BulkUpdatePriceAsync(BulkUpdatePriceRequest request);
    Task<List<BarcodeDataDto>> GetBarcodeDataAsync(List<int> ids); // Lấy dữ liệu để in tem
}