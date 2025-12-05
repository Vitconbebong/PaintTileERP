using Microsoft.EntityFrameworkCore;
using PaintTileERP.Application.DTOs.Order;
using PaintTileERP.Application.Interfaces;
using PaintTileERP.Domain.Entities;
using PaintTileERP.Infrastructure.Persistence;

namespace PaintTileERP.Infrastructure.Services;

public class OrderService : IOrderService
{
    private readonly PaintTileDbContext _context;
    private readonly IUnitConversionService _conversionService;

    public OrderService(PaintTileDbContext context, IUnitConversionService conversionService)
    {
        _context = context;
        _conversionService = conversionService;
    }

    public async Task<Order> CreateOrderAsync(CreateOrderRequest request)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            // 1. Validate customer
            var customer = await _context.Customers.FindAsync(request.CustomerId);
            if (customer == null) throw new InvalidOperationException("Khách hàng không tồn tại");

            // 2. Khởi tạo Order
            var order = new Order
            {
                OrderCode = "DH-" + DateTime.Now.ToString("yyMMddHHmmss"),
                CustomerId = request.CustomerId,
                OrderDate = DateTime.Now,
                Note = request.Note,
                OrderStatus = 1,
                PaymentStatus = 0,
                IsDeleted = false,
                SubTotal = 0m,
                TotalAmount = 0m,
                PaidAmount = request.PaidAmount,
                RemainingAmount = 0m,
                OrderDetails = new List<OrderDetail>()
            };

            var stockTxToAdd = new List<StockTransaction>();
            int warehouseId = request.WarehouseId > 0 ? request.WarehouseId : 1;
            decimal totalOrderAmount = 0m;

            foreach (var item in request.Items)
            {
                var product = await _context.Products.FindAsync(item.ProductId);
                if (product == null) throw new InvalidOperationException($"Sản phẩm ID {item.ProductId} không tồn tại");

                // Tính giá bán
                decimal finalPrice = item.UnitPrice;
                if (finalPrice == 0m)
                {
                    if (string.Equals(customer.CustomerType, "DAI_LY", StringComparison.OrdinalIgnoreCase))
                        finalPrice = product.WholesalePrice ?? 0m;
                    else
                        finalPrice = product.RetailPrice ?? 0m;
                }

                decimal lineTotal = (item.Quantity * finalPrice) - item.Discount;
                if (lineTotal < 0m) lineTotal = 0m;
                totalOrderAmount += lineTotal;

                // Quy đổi đơn vị
                var conversionResult = await _conversionService.CalculateBaseQuantityAsync(item.ProductId, item.UnitId, item.Quantity);
                decimal quantityDeduced = conversionResult.RoundedBaseQuantity;

                // Trừ kho
                var inventory = await _context.Inventories
                    .FirstOrDefaultAsync(x => x.ProductId == item.ProductId
                                           && x.BatchId == item.BatchId
                                           && x.WarehouseId == warehouseId);

                decimal currentStock = inventory?.Quantity ?? 0m;
                if (inventory == null || currentStock < quantityDeduced)
                {
                    throw new InvalidOperationException($"Sản phẩm ID {item.ProductId} thiếu hàng! Cần: {quantityDeduced}, Tồn: {currentStock}");
                }

                inventory.Quantity = currentStock - quantityDeduced;

                // Add Detail
                order.OrderDetails.Add(new OrderDetail
                {
                    ProductId = item.ProductId,
                    BatchId = item.BatchId,
                    UnitId = item.UnitId,
                    Quantity = item.Quantity,
                    UnitPrice = finalPrice,
                    Discount = item.Discount,
                    TotalLine = lineTotal,
                    ColorCode = item.ColorCode
                });

                // Stock Tx
                stockTxToAdd.Add(new StockTransaction
                {
                    ProductId = item.ProductId,
                    WarehouseId = warehouseId,
                    BatchId = item.BatchId,
                    TransactionType = "EXPORT_SALES",
                    Quantity = -quantityDeduced,
                    ReferenceDoc = order.OrderCode,
                    UserCreated = "System",
                    TransactionDate = DateTime.Now
                });
            }

            // 3. Finalize Order
            order.SubTotal = totalOrderAmount;
            order.TotalAmount = totalOrderAmount;
            order.RemainingAmount = order.TotalAmount - order.PaidAmount;

            if (order.PaidAmount >= order.TotalAmount) order.PaymentStatus = 2;
            else if (order.PaidAmount > 0m) order.PaymentStatus = 1;
            else order.PaymentStatus = 0;

            // 4. Check Credit Limit
            decimal newDebt = order.RemainingAmount ?? 0m;

            if (newDebt > 0m && (customer.MaxDebtLimit ?? 0m) > 0m)
            {
                decimal currentDebt = customer.CurrentDebt ?? 0m;
                decimal futureDebt = currentDebt + newDebt;

                if (futureDebt > customer.MaxDebtLimit && !request.IgnoreCreditLimit)
                {
                    throw new InvalidOperationException($"CREDIT_LIMIT_EXCEEDED: Vượt hạn mức! Nợ mới: {futureDebt:N0}, Hạn mức: {customer.MaxDebtLimit:N0}");
                }
            }

            // 5. Cập nhật Nợ khách hàng & Ghi Sổ Cái
            if (newDebt > 0m)
            {
                customer.CurrentDebt = (customer.CurrentDebt ?? 0m) + newDebt;

                // --- GHI SỔ CÁI CÔNG NỢ (QUAN TRỌNG) ---
                _context.CustomerTransactions.Add(new CustomerTransaction
                {
                    CustomerId = customer.Id,
                    TransactionType = "INVOICE", // Mua nợ
                    Amount = newDebt, // Số dương
                    BalanceAfter = customer.CurrentDebt,
                    CreatedBy = "System",
                    CreatedDate = DateTime.Now
                    // ReferenceId sẽ tự map khi Order có ID
                });
            }

            _context.Orders.Add(order);
            _context.StockTransactions.AddRange(stockTxToAdd);

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return order;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }
}