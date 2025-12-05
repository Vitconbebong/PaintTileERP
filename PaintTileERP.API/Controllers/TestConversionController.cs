using Microsoft.AspNetCore.Mvc;
using PaintTileERP.Application.Interfaces;

namespace PaintTileERP.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class TestConversionController : ControllerBase
{
    private readonly IUnitConversionService _conversionService;

    public TestConversionController(IUnitConversionService conversionService)
    {
        _conversionService = conversionService;
    }

    // API Test nhanh: Nhập ID sản phẩm, Đơn vị muốn mua, Số lượng -> Xem nó tính ra bao nhiêu
    [HttpGet("calculate")]
    public async Task<IActionResult> Test(int productId, int unitId, decimal quantity)
    {
        try
        {
            var result = await _conversionService.CalculateBaseQuantityAsync(productId, unitId, quantity);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
}