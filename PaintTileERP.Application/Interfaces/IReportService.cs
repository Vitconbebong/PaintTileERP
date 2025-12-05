using PaintTileERP.Application.DTOs.Report;

namespace PaintTileERP.Application.Interfaces;

public interface IReportService
{
    // Lấy toàn bộ số liệu cho trang chủ Dashboard
    // fromDate, toDate: Khoảng thời gian xem biểu đồ
    Task<DashboardSummaryDto> GetDashboardDataAsync(DateTime fromDate, DateTime toDate);
}