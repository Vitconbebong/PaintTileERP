using PaintTileERP.Domain.Entities;

namespace PaintTileERP.Application.Interfaces;

public class ConversionResult
{
    public decimal BaseQuantity { get; set; } // Số lượng sau quy đổi (theo đơn vị gốc)
    public decimal RoundedBaseQuantity { get; set; } // Số lượng làm tròn (để xuất kho)
    public string UnitName { get; set; } = string.Empty; // Tên đơn vị gốc
    public string Explanation { get; set; } = string.Empty; // Diễn giải: "50m2 = 34.7 Hộp -> Làm tròn 35 Hộp"
}

public interface IUnitConversionService
{
    // Hàm tính toán cốt lõi
    Task<ConversionResult> CalculateBaseQuantityAsync(int productId, int fromUnitId, decimal quantity);
}