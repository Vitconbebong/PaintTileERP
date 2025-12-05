using Microsoft.EntityFrameworkCore;
using PaintTileERP.Application.DTOs.Finance;
using PaintTileERP.Application.Interfaces;
using PaintTileERP.Domain.Entities;
using PaintTileERP.Infrastructure.Persistence;

namespace PaintTileERP.Infrastructure.Services;

public class FinanceService : IFinanceService
{
    private readonly PaintTileDbContext _context;

    public FinanceService(PaintTileDbContext context)
    {
        _context = context;
    }

    public async Task<string> CreateTransactionAsync(CreateTransactionRequest request)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            // A. Tạo Phiếu Thu/Chi
            var cashFlow = new CashFlow
            {
                VoucherCode = (request.Type == "IN" ? "PT-" : "PC-") + DateTime.Now.ToString("yyMMddHHmm"),
                TransactionType = request.Type,
                Category = request.Category,
                Amount = request.Amount,
                PaymentMethod = request.PaymentMethod,
                Description = request.Description,
                TransactionDate = DateTime.Now
            };
            _context.CashFlows.Add(cashFlow);

            // B. Xử lý Thu nợ Khách hàng
            if (request.Type == "IN" && request.Category == "THU_NO" && request.CustomerId.HasValue)
            {
                var customer = await _context.Customers.FindAsync(request.CustomerId);
                if (customer == null) throw new Exception("Khách hàng không tồn tại");

                customer.CurrentDebt = (customer.CurrentDebt ?? 0m) - request.Amount; // Giảm nợ

                // FIFO Allocation (Trừ nợ đơn cũ)
                if (request.IsFifoAllocation)
                {
                    var unpaidOrders = await _context.Orders
                        .Where(o => o.CustomerId == request.CustomerId && (o.RemainingAmount ?? 0) > 0 && o.IsDeleted == false)
                        .OrderBy(o => o.OrderDate)
                        .ToListAsync();

                    decimal amountToAllocate = request.Amount;

                    foreach (var order in unpaidOrders)
                    {
                        if (amountToAllocate <= 0) break;

                        decimal amountNeeded = order.RemainingAmount ?? 0m;
                        decimal amountPaying = Math.Min(amountToAllocate, amountNeeded);

                        order.PaidAmount = (order.PaidAmount ?? 0m) + amountPaying;
                        order.RemainingAmount = (order.RemainingAmount ?? 0m) - amountPaying;

                        if (order.RemainingAmount == 0) order.PaymentStatus = 2;
                        else order.PaymentStatus = 1;

                        amountToAllocate -= amountPaying;
                    }
                }

                // Ghi sổ cái
                _context.CustomerTransactions.Add(new CustomerTransaction
                {
                    CustomerId = customer.Id,
                    TransactionType = "PAYMENT", // Trả tiền
                    Amount = -request.Amount, // Số âm (Giảm nợ)
                    BalanceAfter = customer.CurrentDebt,
                    CreatedBy = "System",
                    ReferenceId = cashFlow.Id
                });
            }

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return cashFlow.VoucherCode;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }
}