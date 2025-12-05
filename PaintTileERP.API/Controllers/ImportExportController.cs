using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PaintTileERP.Application.DTOs.Excel; // Cần import DTO này
using PaintTileERP.Application.Interfaces;

namespace PaintTileERP.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize(Roles = "Admin,Warehouse")] // Chỉ Admin và Thủ kho được dùng
public class ImportExportController : ControllerBase
{
    private readonly IExcelService _excelService;

    public ImportExportController(IExcelService excelService)
    {
        _excelService = excelService;
    }

    /// <summary>
    /// Tải file Excel mẫu để nhập liệu sản phẩm.
    /// </summary>
    [HttpGet("template")]
    public async Task<IActionResult> DownloadTemplate()
    {
        var fileContent = await _excelService.GenerateTemplateAsync();
        string fileName = "Mau_Nhap_SanPham.xlsx";
        return File(fileContent, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
    }

    /// <summary>
    /// Upload file Excel để nhập hàng loạt.
    /// Trả về kết quả thành công hoặc file Excel chứa dòng lỗi.
    /// </summary>
    [HttpPost("import-products")]
    [ProducesResponseType(typeof(ImportResultDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ImportProducts(IFormFile file)
    {
        if (file == null || file.Length == 0) return BadRequest(new { Error = "Vui lòng chọn file Excel" });

        try
        {
            using var stream = file.OpenReadStream();
            var result = await _excelService.ImportProductsAsync(stream);

            // Nếu có lỗi dòng -> Trả về file Excel đánh dấu lỗi
            if (!result.IsSuccess && result.ErrorFile != null)
            {
                return File(result.ErrorFile,
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    result.ErrorFileName ?? "Error.xlsx");
            }

            return Ok(new { result.Message, result.SuccessCount });
        }
        catch (Exception ex)
        {
            return BadRequest(new { Error = ex.Message });
        }
    }
}