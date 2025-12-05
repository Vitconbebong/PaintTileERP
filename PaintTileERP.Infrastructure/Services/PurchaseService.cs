using Microsoft.EntityFrameworkCore;
using PaintTileERP.Application.DTOs.Purchase;
using PaintTileERP.Application.Interfaces;
using PaintTileERP.Domain.Entities;
using PaintTileERP.Infrastructure.Persistence;

namespace PaintTileERP.Infrastructure.Services;

public class PurchaseService : IPurchaseService
{
    private readonly PaintTileDbContext _context;
    private readonly IUnitConversionService _conversionService;

    public PurchaseService(PaintTileDbContext context, IUnitConversionService conversionService)
    {
        _context = context;
        _conversionService = conversionService;
    }

    public async Task<PurchaseOrder> CreatePoAsync(CreatePoRequest request)
    {
        var po = new PurchaseOrder
        {
            PoCode = "PO-" + DateTime.Now.ToString("yyMMddHHmm"),
            SupplierId = request.SupplierId,
            OrderDate = DateTime.Now,
            ExpectedDate = request.ExpectedDate,
            Status = "NEW",
            Note = request.Note,
            IsDeleted = false,
            Details = new List<PurchaseOrderDetail>()
        };

        decimal total = 0;
        foreach (var item in request.Items)
        {
            po.Details.Add(new PurchaseOrderDetail
            {
                ProductId = item.ProductId,
                UnitId = item.UnitId,
                QuantityOrdered = item.Quantity,
                QuantityReceived = 0,
                UnitPrice = item.UnitPrice // UnitPrice trong Entity cần là decimal (không null) hoặc xử lý ở đây
            });
            total += (item.Quantity * item.UnitPrice);
        }
        po.TotalAmount = total;

        _context.PurchaseOrders.Add(po);
        await _context.SaveChangesAsync();
        return po;
    }

    public async Task<string> ReceiveGoodsAsync(ReceiveGoodsRequest request)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var po = await _context.PurchaseOrders
                .Include(p => p.Details)
                .FirstOrDefaultAsync(p => p.Id == request.PurchaseOrderId);

            if (po == null) throw new Exception("Đơn đặt hàng không tồn tại");
            if (po.Status == "COMPLETED") throw new Exception("Đơn hàng này đã nhập kho xong rồi");

            var gr = new GoodsReceipt
            {
                GrCode = "GR-" + DateTime.Now.ToString("yyMMddHHmm"),
                PurchaseOrderId = po.Id,
                WarehouseId = request.WarehouseId,
                ReceivedDate = DateTime.Now,
                Note = request.Note,
                CreatedBy = "System",
                Details = new List<GoodsReceiptDetail>()
            };

            decimal totalImportValue = 0;

            foreach (var poDetail in po.Details)
            {
                // --- BƯỚC SỬA QUAN TRỌNG: ÉP KIỂU DỮ LIỆU AN TOÀN ---
                int productId = poDetail.ProductId;   // Fix lỗi int? -> int
                int unitId = poDetail.UnitId;         // Fix lỗi int? -> int
                decimal qtyOrdered = poDetail.QuantityOrdered; // Fix lỗi decimal? -> decimal
                decimal unitPrice = poDetail.UnitPrice;
                // -----------------------------------------------------

                // 1. Quy đổi ra đơn vị gốc
                // (Sử dụng biến productId, unitId, qtyOrdered vừa tạo ở trên)
                var conversion = await _conversionService.CalculateBaseQuantityAsync(productId, unitId, qtyOrdered);
                decimal baseQtyInfo = conversion.BaseQuantity;

                // 2. Tính giá vốn nhập kho
                decimal costPerBaseUnit = 0;
                if (baseQtyInfo > 0)
                    costPerBaseUnit = (qtyOrdered * unitPrice) / baseQtyInfo;

                // 3. Tính WAC (Giá vốn bình quân)
                var inventory = await _context.Inventories
                    .FirstOrDefaultAsync(i => i.WarehouseId == request.WarehouseId && i.ProductId == productId);

                decimal currentStock = inventory?.Quantity ?? 0;

                var product = await _context.Products.FindAsync(productId);
                decimal currentCost = product?.ImportPrice ?? 0;

                decimal newWacPrice = currentCost;
                if ((currentStock + baseQtyInfo) > 0)
                {
                    newWacPrice = ((currentStock * currentCost) + (baseQtyInfo * costPerBaseUnit)) / (currentStock + baseQtyInfo);
                }

                if (product != null) product.ImportPrice = newWacPrice;

                // 4. Cập nhật Tồn kho
                if (inventory == null)
                {
                    inventory = new Inventory
                    {
                        WarehouseId = request.WarehouseId,
                        ProductId = productId, // Dùng biến int chuẩn
                        Quantity = 0,
                        BatchId = null
                    };
                    _context.Inventories.Add(inventory);
                }
                inventory.Quantity += baseQtyInfo;

                // 5. Lưu chi tiết phiếu nhập (GR Detail)
                gr.Details.Add(new GoodsReceiptDetail
                {
                    ProductId = productId, // Dùng biến int chuẩn -> HẾT LỖI DÒNG 117
                    UnitId = unitId,       // Dùng biến int chuẩn
                    Quantity = qtyOrdered,
                    ImportPrice = costPerBaseUnit,
                    BatchId = null
                });

                // Cập nhật lại vào PO Detail
                poDetail.QuantityReceived = qtyOrdered;
                totalImportValue += (qtyOrdered * unitPrice);

                // 6. Ghi thẻ kho (Stock Transaction)
                _context.StockTransactions.Add(new StockTransaction
                {
                    ProductId = productId, // Dùng biến int chuẩn -> HẾT LỖI DÒNG 141
                    WarehouseId = request.WarehouseId,
                    TransactionType = "IMPORT_PO",
                    Quantity = baseQtyInfo,
                    ReferenceDoc = gr.GrCode,
                    UserCreated = "System",
                    TransactionDate = DateTime.Now
                });
            }

            // D. Ghi Nợ NCC (Fix lỗi Supplier không có CurrentDebt)
            var supplier = await _context.Suppliers.FindAsync(po.SupplierId);
            if (supplier != null)
            {
                // Fix lỗi decimal?: Dùng ?? 0
                supplier.CurrentDebt = (supplier.CurrentDebt ?? 0) + totalImportValue;
            }

            _context.GoodsReceipts.Add(gr);
            po.Status = "COMPLETED";

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return gr.GrCode;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }
}