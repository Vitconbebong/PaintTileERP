namespace PaintTileERP.Application.DTOs.Report;

public class RevenueChartDto
{
    public string Date { get; set; } = string.Empty;
    public decimal Revenue { get; set; }
    public decimal Profit { get; set; }
}

public class TopProductDto
{
    public string ProductName { get; set; } = string.Empty;
    public decimal QuantitySold { get; set; }
    public decimal TotalAmount { get; set; }
}

public class LowStockDto
{
    public string ProductName { get; set; } = string.Empty;
    public string WarehouseName { get; set; } = string.Empty;
    public decimal CurrentStock { get; set; }
    public string UnitName { get; set; } = string.Empty;
}

public class DashboardSummaryDto
{
    public decimal TotalRevenueToday { get; set; }
    public int TotalOrdersToday { get; set; }
    public decimal TotalDebt { get; set; }

    public List<RevenueChartDto> RevenueChart { get; set; } = new();
    public List<TopProductDto> TopProducts { get; set; } = new();
    public List<LowStockDto> LowStockItems { get; set; } = new();
}