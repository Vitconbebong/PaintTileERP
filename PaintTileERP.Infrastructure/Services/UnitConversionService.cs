using Microsoft.EntityFrameworkCore;
using PaintTileERP.Application.Interfaces;
using PaintTileERP.Infrastructure.Persistence;

namespace PaintTileERP.Infrastructure.Services;

public class UnitConversionService : IUnitConversionService
{
    private readonly PaintTileDbContext _context;

    public UnitConversionService(PaintTileDbContext context)
    {
        _context = context;
    }

    public async Task<ConversionResult> CalculateBaseQuantityAsync(int productId, int fromUnitId, decimal quantity)
    {
        // 1. Lấy thông tin sản phẩm và đơn vị gốc
        var product = await _context.Products
            .Include(p => p.BaseUnit)
            .FirstOrDefaultAsync(p => p.Id == productId);

        if (product == null) throw new Exception("Sản phẩm không tồn tại");

        // 2. Nếu đơn vị mua trùng đơn vị gốc (Ví dụ mua Hộp)
        if (fromUnitId == product.BaseUnitId)
        {
            return new ConversionResult
            {
                BaseQuantity = quantity,
                RoundedBaseQuantity = quantity, // Không cần làm tròn nếu bán theo đơn vị gốc
                UnitName = product.BaseUnit.UnitName,
                Explanation = $"Giữ nguyên: {quantity} {product.BaseUnit.UnitName}"
            };
        }

        // 3. Tìm công thức quy đổi trong DB
        // Trường hợp A: Đổi XUÔI (From -> Base). Ví dụ: 1 Thùng = 4 Lon. Mua 2 Thùng -> 8 Lon.
        var conversion = await _context.ProductUnitConversions
            .FirstOrDefaultAsync(x => x.ProductId == productId && x.FromUnitId == fromUnitId && x.ToUnitId == product.BaseUnitId);

        decimal factor = 1;
        bool isDivisor = false; // Cờ đánh dấu phép chia

        if (conversion != null)
        {
            factor = conversion.ConversionFactor;
        }
        else
        {
            // Trường hợp B: Đổi NGƯỢC (Base -> From). Ví dụ: 1 Hộp = 1.44 m2. Khách mua m2 -> Quy về Hộp.
            var reverseConversion = await _context.ProductUnitConversions
                .FirstOrDefaultAsync(x => x.ProductId == productId && x.FromUnitId == product.BaseUnitId && x.ToUnitId == fromUnitId);

            if (reverseConversion == null) throw new Exception($"Chưa cấu hình quy đổi giữa đơn vị ID {fromUnitId} và {product.BaseUnitId}");

            factor = reverseConversion.ConversionFactor;
            isDivisor = true; // Phải dùng phép chia
        }

        // 4. Tính toán
        decimal exactQty;
        if (isDivisor)
        {
            // Ví dụ: Mua 50m2. 1 Hộp = 1.44m2. -> Số hộp = 50 / 1.44 = 34.722...
            if (factor == 0) throw new Exception("Hệ số quy đổi bằng 0!");
            exactQty = quantity / factor;
        }
        else
        {
            // Ví dụ: Mua 2 Thùng. 1 Thùng = 4 Lon. -> Số lon = 2 * 4 = 8.
            exactQty = quantity * factor;
        }

        // 5. Làm tròn (Logic nghiệp vụ Gạch: Luôn làm tròn lên cho đủ m2 lát sàn)
        // Nếu là Gạch (Unit gốc là Hộp/Viên) -> Ceiling. Nếu là Sơn (Lít/Kg) -> Có thể giữ số lẻ.
        // Ở đây tôi mặc định làm tròn lên (Ceiling) cho an toàn kho.
        decimal roundedQty = Math.Ceiling(exactQty);

        return new ConversionResult
        {
            BaseQuantity = exactQty,
            RoundedBaseQuantity = roundedQty,
            UnitName = product.BaseUnit.UnitName,
            Explanation = $"Quy đổi: {quantity} (ID {fromUnitId}) = {exactQty:N2} {product.BaseUnit.UnitName}. Làm tròn xuất kho: {roundedQty}"
        };
    }
}