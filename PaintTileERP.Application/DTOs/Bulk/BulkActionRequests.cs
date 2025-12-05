using System.ComponentModel.DataAnnotations;

namespace PaintTileERP.Application.DTOs.Bulk;

public class BulkDeleteRequest
{
    [MinLength(1, ErrorMessage = "Vui lòng chọn ít nhất 1 sản phẩm để xóa")]
    public List<int> Ids { get; set; } = new();
}

public class BulkUpdatePriceRequest
{
    [MinLength(1, ErrorMessage = "Vui lòng chọn ít nhất 1 sản phẩm")]
    public List<int> Ids { get; set; } = new();

    // Cho phép số âm (giảm giá), nhưng không nên quá -100%
    [Range(-99, 1000, ErrorMessage = "Phần trăm điều chỉnh không hợp lệ")]
    public decimal Percentage { get; set; }

    public string PriceType { get; set; } = "RETAIL"; // RETAIL hoặc IMPORT
}

public class BarcodeDataDto
{
    public string ProductName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public decimal Price { get; set; }
}