using MiniExcelLibs.Attributes;

namespace PaintTileERP.Application.DTOs.Excel;

public class ProductImportDto
{
    [ExcelColumnName("Mã SKU")]
    public string Sku { get; set; } = string.Empty;

    [ExcelColumnName("Tên Sản Phẩm")]
    public string ProductName { get; set; } = string.Empty;

    [ExcelColumnName("ID Danh Mục")]
    public int CategoryId { get; set; }

    [ExcelColumnName("ID Thương Hiệu")]
    public int BrandId { get; set; }

    [ExcelColumnName("ID Đơn Vị")]
    public int BaseUnitId { get; set; }

    [ExcelColumnName("Giá Nhập")]
    public decimal ImportPrice { get; set; }

    [ExcelColumnName("Giá Bán Lẻ")]
    public decimal RetailPrice { get; set; }
}

public class ProductImportErrorDto : ProductImportDto
{
    [ExcelColumnName("Lỗi Chi Tiết")]
    public string ErrorReason { get; set; } = string.Empty;
}

public class ImportResultDto
{
    public bool IsSuccess { get; set; }
    public string Message { get; set; } = string.Empty;
    public int SuccessCount { get; set; }
    public byte[]? ErrorFile { get; set; }
    public string? ErrorFileName { get; set; }
}