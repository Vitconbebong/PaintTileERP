using PaintTileERP.Application.DTOs.Excel;

namespace PaintTileERP.Application.Interfaces;

public interface IExcelService
{
    // Trả về file mẫu (dạng byte array)
    Task<byte[]> GenerateTemplateAsync();

    // Nhập file, trả về kết quả (VD: "Thêm 5, Sửa 2")
    Task<ImportResultDto> ImportProductsAsync(Stream fileStream);
}