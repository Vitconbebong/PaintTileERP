using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniExcelLibs;
using PaintTileERP.Application.Interfaces;

namespace PaintTileERP.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class ReportsController : ControllerBase
{
    private readonly IReportService _reportService;

    public ReportsController(IReportService reportService)
    {
        _reportService = reportService;
    }

    // 1. Lấy dữ liệu hiển thị lên Web
    // GET: api/Reports/dashboard?from=2023-12-01&to=2023-12-31
    [HttpGet("dashboard")]
    public async Task<IActionResult> GetDashboard(DateTime? from, DateTime? to)
    {
        var fromDate = from ?? DateTime.Now.AddDays(-30); // Mặc định 30 ngày
        var toDate = to ?? DateTime.Now;

        var data = await _reportService.GetDashboardDataAsync(fromDate, toDate);
        return Ok(data);
    }

    // 2. Xuất báo cáo ra Excel (Requirement: In ra file excel)
    [HttpGet("export-excel")]
    public async Task<IActionResult> ExportToExcel(DateTime? from, DateTime? to)
    {
        var fromDate = from ?? DateTime.Now.AddDays(-30);
        var toDate = to ?? DateTime.Now;

        // Lấy dữ liệu từ Service
        var data = await _reportService.GetDashboardDataAsync(fromDate, toDate);

        var stream = new MemoryStream();

        // Tạo nhiều Sheet trong 1 file Excel
        var sheets = new Dictionary<string, object>
        {
            { "Doanh Thu Ngay", data.RevenueChart },
            { "Top San Pham", data.TopProducts },
            { "Canh Bao Ton Kho", data.LowStockItems }
        };

        await stream.SaveAsAsync(sheets);
        stream.Seek(0, SeekOrigin.Begin);

        string fileName = $"BaoCao_{DateTime.Now:yyyyMMdd}.xlsx";
        return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
    }
}