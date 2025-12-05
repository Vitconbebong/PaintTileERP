using Microsoft.EntityFrameworkCore;
using PaintTileERP.Application.DTOs.Inventory;
using PaintTileERP.Application.Interfaces;
using PaintTileERP.Domain.Entities;
using PaintTileERP.Infrastructure.Persistence;

namespace PaintTileERP.Infrastructure.Services;

public class InventoryService : IInventoryService
{
    private readonly PaintTileDbContext _context;
    private readonly IUnitConversionService _conversionService;

    public InventoryService(PaintTileDbContext context, IUnitConversionService conversionService)
    {
        _context = context;
        _conversionService = conversionService;
    }

    public async Task<string> ImportStockAsync(ImportStockRequest request)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var warehouse = await _context.Warehouses.FindAsync(request.WarehouseId);
            if (warehouse == null) throw new Exception("Kho hàng không tồn tại");

            string receiptCode = "PN-" + DateTime.Now.ToString("yyMMddHHmm");

            foreach (var item in request.Items)
            {
                // 1. Quy đổi
                var conversion = await _conversionService.CalculateBaseQuantityAsync(item.ProductId, item.UnitId, item.Quantity);
                decimal baseQty = conversion.BaseQuantity;

                // 2. Xử lý Lô
                int? batchId = null;
                if (!string.IsNullOrEmpty(item.BatchCode))
                {
                    var batch = await _context.ProductBatches
                        .FirstOrDefaultAsync(b => b.ProductId == item.ProductId && b.BatchCode == item.BatchCode);

                    if (batch == null)
                    {
                        batch = new ProductBatch
                        {
                            ProductId = item.ProductId,
                            BatchCode = item.BatchCode,
                            ManufacturingDate = item.ManufacturingDate,
                            IsDeleted = false
                        };
                        _context.ProductBatches.Add(batch);
                        await _context.SaveChangesAsync();
                    }
                    batchId = batch.Id;
                }

                // 3. Tồn kho
                var inventory = await _context.Inventories
                    .FirstOrDefaultAsync(i => i.WarehouseId == request.WarehouseId
                                           && i.ProductId == item.ProductId
                                           && i.BatchId == batchId);

                decimal currentStock = inventory?.Quantity ?? 0;

                if (inventory == null)
                {
                    inventory = new Inventory
                    {
                        WarehouseId = request.WarehouseId,
                        ProductId = item.ProductId,
                        BatchId = batchId,
                        Quantity = 0
                    };
                    _context.Inventories.Add(inventory);
                }
                inventory.Quantity += baseQty;

                // 4. Giá vốn WAC
                var product = await _context.Products.FindAsync(item.ProductId);
                if (product != null)
                {
                    decimal conversionRatio = (item.Quantity == 0) ? 1 : (baseQty / item.Quantity);
                    decimal baseImportPrice = item.ImportPrice / conversionRatio;

                    decimal oldCost = product.ImportPrice ?? 0;
                    decimal newTotalQty = currentStock + baseQty;

                    if (newTotalQty > 0)
                    {
                        decimal newWac = ((currentStock * oldCost) + (baseQty * baseImportPrice)) / newTotalQty;
                        product.ImportPrice = newWac;

                        // Lưu lịch sử giá (Chỉ lưu nếu giá thay đổi đáng kể để đỡ rác DB)
                        if (Math.Abs(oldCost - newWac) > 100)
                        {
                            _context.ProductPrices.Add(new ProductPrice
                            {
                                Product = product,
                                PriceType = "IMPORT",
                                Price = newWac,
                                EffectiveFrom = DateTime.Now,
                                CreatedBy = "System"
                            });
                        }
                    }
                }

                // 5. Thẻ kho
                _context.StockTransactions.Add(new StockTransaction
                {
                    ProductId = item.ProductId,
                    WarehouseId = request.WarehouseId,
                    BatchId = batchId,
                    TransactionType = "IMPORT_DIRECT",
                    Quantity = baseQty,
                    ReferenceDoc = receiptCode,
                    UserCreated = "System",
                    TransactionDate = DateTime.Now
                });
            }

            // 6. Tài chính
            if (request.PaidAmount > 0)
            {
                _context.CashFlows.Add(new CashFlow
                {
                    VoucherCode = "PC-" + receiptCode,
                    TransactionType = "OUT",
                    Category = "NHAP_HANG",
                    Amount = request.PaidAmount,
                    Description = $"Chi tiền nhập hàng {receiptCode}",
                    TransactionDate = DateTime.Now
                });
            }

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return receiptCode;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<List<BatchDto>> GetBatchesByProductAsync(int productId)
    {
        return await _context.ProductBatches
            .Where(b => b.ProductId == productId && !b.IsDeleted.GetValueOrDefault())
            .Select(b => new BatchDto
            {
                Id = b.Id,
                BatchCode = b.BatchCode,
                ManufacturingDate = b.ManufacturingDate,
                Note = b.Note,
                CurrentQuantity = b.Inventories.Sum(i => i.Quantity ?? 0)
            })
            .AsNoTracking()
            .ToListAsync();
    }

    // --- HÀM GIỮ HÀNG (QUAN TRỌNG) ---
    public async Task ReserveStockAsync(int orderId, int warehouseId, int productId, int? batchId, decimal quantity)
    {
        // 1. Kiểm tra tồn kho thực tế
        var inventory = await _context.Inventories
            .FirstOrDefaultAsync(i => i.WarehouseId == warehouseId && i.ProductId == productId && i.BatchId == batchId);

        decimal currentStock = inventory?.Quantity ?? 0;

        // 2. Tính tổng đang giữ (của các đơn hàng khác còn hiệu lực)
        var reserved = await _context.StockReservations
            .Where(r => r.WarehouseId == warehouseId
                     && r.ProductId == productId
                     && r.BatchId == batchId
                     && r.ExpiresAt > DateTime.Now)
            .SumAsync(r => r.Quantity);

        decimal available = currentStock - reserved;

        // 3. Kiểm tra khả dụng
        if (available < quantity)
        {
            throw new Exception($"Không đủ hàng khả dụng! Tồn: {currentStock}, Đang giữ: {reserved}, Khả dụng: {available}");
        }

        // 4. Tạo phiếu giữ chỗ
        _context.StockReservations.Add(new StockReservation
        {
            OrderId = orderId,
            WarehouseId = warehouseId,
            ProductId = productId,
            BatchId = batchId,
            Quantity = quantity,
            ReservedAt = DateTime.Now,
            ExpiresAt = DateTime.Now.AddMinutes(30) // Giữ 30 phút
        });

        await _context.SaveChangesAsync();
    }
}