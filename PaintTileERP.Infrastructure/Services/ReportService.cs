using Microsoft.EntityFrameworkCore;
using PaintTileERP.Application.DTOs.Report;
using PaintTileERP.Application.Interfaces;
using PaintTileERP.Infrastructure.Persistence;
using System.Globalization;

namespace PaintTileERP.Infrastructure.Services;

public class ReportService : IReportService
{
    private readonly PaintTileDbContext _context;

    public ReportService(PaintTileDbContext context)
    {
        _context = context;
    }

    public async Task<DashboardSummaryDto> GetDashboardDataAsync(DateTime fromDate, DateTime toDate)
    {
        var summary = new DashboardSummaryDto();

        // 1. Tổng quan hôm nay
        var today = DateTime.Today;
        summary.TotalOrdersToday = await _context.Orders
            .CountAsync(o => o.OrderDate >= today && o.IsDeleted == false);

        summary.TotalRevenueToday = await _context.Orders
            .Where(o => o.OrderDate >= today && o.IsDeleted == false)
            .SumAsync(o => (decimal?)(o.TotalAmount) ?? 0m); // Logic A: Tính trên đơn hàng

        summary.TotalDebt = await _context.Customers
            .Where(c => c.IsDeleted == false)
            .SumAsync(c => c.CurrentDebt ?? 0);

        // 2. Biểu đồ Doanh thu (Theo Đơn hàng)
        var revenueData = await _context.Orders
            .Where(o => o.OrderDate >= fromDate && o.OrderDate <= toDate && o.IsDeleted == false)
            .GroupBy(o => o.OrderDate.Value.Date)
            .Select(g => new
            {
                Date = g.Key,
                Revenue = g.Sum(x => (decimal?)(x.TotalAmount) ?? 0m)
            })
            .OrderBy(x => x.Date)
            .ToListAsync();

        summary.RevenueChart = revenueData.Select(x => new RevenueChartDto
        {
            Date = x.Date.ToString("dd/MM"),
            Revenue = x.Revenue,
            Profit = 0 // (Tạm tính bằng 0, muốn tính lãi gộp cần lưu giá vốn lúc bán vào OrderDetail)
        }).ToList();

        // 3. Top 5 Sản phẩm bán chạy (Theo số lượng)
        summary.TopProducts = await _context.OrderDetails
            .Where(d => d.Order.OrderDate >= fromDate && d.Order.OrderDate <= toDate)
            .GroupBy(d => d.Product.ProductName)
            .Select(g => new TopProductDto
            {
                ProductName = g.Key,
                QuantitySold = g.Sum(x => x.Quantity),
                TotalAmount = g.Sum(x => (decimal?)(x.TotalLine) ?? 0)
            })
            .OrderByDescending(x => x.QuantitySold)
            .Take(5)
            .ToListAsync();

        // 4. Cảnh báo tồn kho (Ngưỡng <= 10)
        summary.LowStockItems = await _context.Inventories
            .Include(i => i.Product).ThenInclude(p => p.BaseUnit)
            .Include(i => i.Warehouse)
            .Where(i => i.Quantity <= 10) // <-- Ngưỡng bạn yêu cầu
            .Select(i => new LowStockDto
            {
                ProductName = i.Product.ProductName,
                WarehouseName = i.Warehouse.WarehouseName,
                CurrentStock = i.Quantity ?? 0,
                UnitName = i.Product.BaseUnit.UnitName
            })
            .ToListAsync();

        return summary;
    }
}