using Microsoft.EntityFrameworkCore;
using PaintTileERP.Application.DTOs.Bulk;
using PaintTileERP.Application.Interfaces;
using PaintTileERP.Infrastructure.Persistence;

namespace PaintTileERP.Infrastructure.Services;

public class BulkService : IBulkService
{
    private readonly PaintTileDbContext _context;

    public BulkService(PaintTileDbContext context)
    {
        _context = context;
    }

    public async Task<int> BulkDeleteProductsAsync(List<int> ids)
    {
        if (ids == null || !ids.Any()) return 0;

        // Soft Delete nhanh bằng ExecuteUpdate (EF Core 7+)
        var count = await _context.Products
            .Where(p => ids.Contains(p.Id))
            .ExecuteUpdateAsync(s => s.SetProperty(p => p.IsDeleted, true));

        return count;
    }

    public async Task<int> BulkUpdatePriceAsync(BulkUpdatePriceRequest request)
    {
        if (request.Ids == null || !request.Ids.Any()) return 0;

        // Công thức: Giá Mới = Giá Cũ * (1 + %/100)
        decimal factor = 1 + (request.Percentage / 100);

        if (request.PriceType == "RETAIL")
        {
            return await _context.Products
                .Where(p => request.Ids.Contains(p.Id))
                .ExecuteUpdateAsync(s => s.SetProperty(p => p.RetailPrice, p => p.RetailPrice * factor));
        }
        else
        {
            return await _context.Products
                .Where(p => request.Ids.Contains(p.Id))
                .ExecuteUpdateAsync(s => s.SetProperty(p => p.ImportPrice, p => p.ImportPrice * factor));
        }
    }

    public async Task<List<BarcodeDataDto>> GetBarcodeDataAsync(List<int> ids)
    {
        if (ids == null || !ids.Any()) return new List<BarcodeDataDto>();

        return await _context.Products
            .Where(p => ids.Contains(p.Id))
            .Select(p => new BarcodeDataDto
            {
                Sku = p.Sku,
                ProductName = p.ProductName,
                Price = p.RetailPrice ?? 0
            })
            .AsNoTracking()
            .ToListAsync();
    }
}