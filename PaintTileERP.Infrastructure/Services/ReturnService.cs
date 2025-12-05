using Microsoft.EntityFrameworkCore;
using PaintTileERP.Application.DTOs.Return;
using PaintTileERP.Application.Interfaces;
using PaintTileERP.Domain.Entities;
using PaintTileERP.Infrastructure.Persistence;

namespace PaintTileERP.Infrastructure.Services;

public class ReturnService : IReturnService
{
    private readonly PaintTileDbContext _context;

    public ReturnService(PaintTileDbContext context)
    {
        _context = context;
    }

    public async Task<string> ProcessReturnAsync(CreateReturnRequest request)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            // 1. Kiểm tra đơn hàng gốc
            var order = await _context.Orders.FindAsync(request.OrderId);
            if (order == null) throw new Exception("Đơn hàng không tồn tại");

            // 2. Tìm hoặc Tạo "Kho Hàng Lỗi" (Logic Option B)
            // Ta sẽ tìm kho có tên chứa chữ "Lỗi" hoặc "Trả", nếu chưa có thì tạo mới.
            var returnWarehouse = await _context.Warehouses
                .FirstOrDefaultAsync(w =>
                    w.WarehouseName.Contains("Kho Hàng Lỗi")
                    && w.IsDeleted != true
                );

            if (returnWarehouse == null)
            {
                returnWarehouse = new Warehouse
                {
                    WarehouseName = "Kho Hàng Lỗi (Chờ xử lý)",
                    Address = "Khu vực riêng",
                    IsDeleted = false
                };
                _context.Warehouses.Add(returnWarehouse);
                await _context.SaveChangesAsync(); // Lưu để lấy ID
            }

            // 3. Tạo Phiếu Yêu Cầu Trả (ReturnRequest)
            var returnReq = new ReturnRequest
            {
                OrderId = request.OrderId,
                Reason = request.Note,
                Status = "COMPLETED", // Xử lý xong luôn
                CreatedDate = DateTime.Now,
                RefundAmount = 0 // Sẽ cộng dồn bên dưới
            };
            _context.ReturnRequests.Add(returnReq);
            await _context.SaveChangesAsync();

            decimal totalRefund = 0;

            // 4. Xử lý từng món hàng trả
            foreach (var item in request.Items)
            {
                // Lấy giá bán lúc xưa để hoàn tiền đúng giá đó
                var originalDetail = await _context.OrderDetails
                    .FirstOrDefaultAsync(od => od.OrderId == request.OrderId && od.ProductId == item.ProductId);

                if (originalDetail == null) throw new Exception($"Sản phẩm ID {item.ProductId} không có trong đơn hàng gốc");

                // Tính tiền hoàn: Giá gốc lúc mua * Số lượng trả
                // (Lưu ý: Logic này chưa tính chiết khấu dòng, thực tế cần chia lại tỉ lệ, nhưng tạm thời lấy UnitPrice cho đơn giản)
                decimal refundLine = originalDetail.UnitPrice * item.Quantity;
                totalRefund += refundLine;

                // A. Cộng hàng vào KHO LỖI (Inventories)
                var inventory = await _context.Inventories
                    .FirstOrDefaultAsync(i => i.WarehouseId == returnWarehouse.Id
                                           && i.ProductId == item.ProductId
                                           && i.BatchId == originalDetail.BatchId);

                if (inventory == null)
                {
                    inventory = new Inventory
                    {
                        WarehouseId = returnWarehouse.Id,
                        ProductId = item.ProductId,
                        BatchId = originalDetail.BatchId,
                        Quantity = 0
                    };
                    _context.Inventories.Add(inventory);
                }
                inventory.Quantity += item.Quantity;

                // B. Lưu chi tiết trả
                _context.ReturnDetails.Add(new ReturnDetail
                {
                    ReturnRequestId = returnReq.Id,
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    RefundAmount = refundLine
                });

                // C. Ghi thẻ kho
                _context.StockTransactions.Add(new StockTransaction
                {
                    ProductId = item.ProductId,
                    WarehouseId = returnWarehouse.Id,
                    BatchId = originalDetail.BatchId,
                    TransactionType = "RETURN_IN",
                    Quantity = item.Quantity,
                    ReferenceDoc = $"TRA-{order.OrderCode}",
                    UserCreated = "System"
                });
            }

            // 5. Cập nhật Tổng tiền hoàn & Công nợ khách
            returnReq.RefundAmount = totalRefund;

            var customer = await _context.Customers.FindAsync(order.CustomerId);
            if (customer != null)
            {
                // Giảm nợ cho khách (Tương đương khách trả tiền)
                customer.CurrentDebt -= totalRefund;

                // Ghi lịch sử giao dịch khách hàng
                _context.CustomerTransactions.Add(new CustomerTransaction
                {
                    CustomerId = customer.Id,
                    TransactionType = "RETURN_REFUND",
                    Amount = -totalRefund, // Số âm thể hiện giảm nợ
                    BalanceAfter = customer.CurrentDebt,
                    ReferenceId = returnReq.Id,
                    CreatedBy = "System"
                });
            }

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return $"Hoàn tất trả hàng. Tổng tiền hoàn: {totalRefund:N0} đ. Đã nhập vào {returnWarehouse.WarehouseName}";
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }
}