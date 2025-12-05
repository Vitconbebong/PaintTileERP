using Microsoft.EntityFrameworkCore;
using PaintTileERP.Application.Interfaces;
using PaintTileERP.Application.DTOs.Sales;
using PaintTileERP.Domain.Entities;
using PaintTileERP.Infrastructure.Persistence;

namespace PaintTileERP.Infrastructure.Services;

public class QuotationService : IQuotationService
{
    private readonly PaintTileDbContext _context;

    public QuotationService(PaintTileDbContext context)
    {
        _context = context;
    }

    public async Task<Quotation> CreateQuotationAsync(CreateQuotationRequest request)
    {
        var quote = new Quotation
        {
            QuotationCode = "BG-" + DateTime.Now.ToString("yyMMddHHmm"),
            CustomerId = request.CustomerId,
            ValidUntil = request.ValidUntil,
            Note = request.Note,
            Status = "DRAFT",
            CreatedDate = DateTime.Now
        };

        decimal total = 0;
        foreach (var item in request.Items)
        {
            decimal lineTotal = (item.Quantity * item.UnitPrice) - item.Discount;
            total += lineTotal;

            _context.QuotationDetails.Add(new QuotationDetail
            {
                Quotation = quote,
                ProductId = item.ProductId,
                UnitId = item.UnitId,
                Quantity = item.Quantity,
                UnitPrice = item.UnitPrice,
                TotalLine = lineTotal
            });
        }
        quote.TotalAmount = total;

        _context.Quotations.Add(quote);
        await _context.SaveChangesAsync();
        return quote;
    }

    public async Task<Order> ConvertToOrderAsync(int quotationId)
    {
        using var tran = await _context.Database.BeginTransactionAsync();
        try
        {
            // 1. Lấy thông tin báo giá
            var quote = await _context.Quotations
                .Include(q => q.QuotationDetails)
                .FirstOrDefaultAsync(q => q.Id == quotationId);

            if (quote == null) throw new Exception("Báo giá không tồn tại");
            if (quote.Status == "CONVERTED") throw new Exception("Báo giá này đã được chuyển thành đơn hàng rồi");

            // 2. Tạo Order Header
            var order = new Order
            {
                OrderCode = "DH-FROM-" + quote.QuotationCode,
                CustomerId = quote.CustomerId ?? 0,
                OrderDate = DateTime.Now,
                Note = $"Chuyển từ báo giá {quote.QuotationCode}. {quote.Note}",
                OrderStatus = 0, // Mới tạo
                SubTotal = quote.TotalAmount ?? 0m,
                TotalAmount = quote.TotalAmount ?? 0m,
                PaymentStatus = 0
            };
            _context.Orders.Add(order);

            // 3. Copy Chi tiết
            foreach (var qDetail in quote.QuotationDetails)
            {
                // Lưu ý: Lúc này chưa trừ kho ngay, để nhân viên kho xác nhận Batch sau
                // Hoặc nếu muốn trừ ngay thì gọi lại logic OrderService (nhưng ở đây làm đơn giản là copy)
                _context.OrderDetails.Add(new OrderDetail
                {
                    Order = order,
                    ProductId = qDetail.ProductId,
                    UnitId = qDetail.UnitId,
                    Quantity = qDetail.Quantity,
                    UnitPrice = qDetail.UnitPrice,
                    TotalLine = qDetail.TotalLine,
                    BatchId = null // Báo giá thường chưa chốt lô, nhân viên sẽ sửa sau
                });
            }

            // 4. Cập nhật trạng thái Báo giá
            quote.Status = "CONVERTED";

            await _context.SaveChangesAsync();
            await tran.CommitAsync();
            return order;
        }
        catch
        {
            await tran.RollbackAsync();
            throw;
        }
    }
}