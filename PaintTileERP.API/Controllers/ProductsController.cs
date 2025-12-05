using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PaintTileERP.Application.DTOs.Product;
using PaintTileERP.Application.Interfaces;
using PaintTileERP.Domain.Entities;

namespace PaintTileERP.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductsController(IProductService productService)
    {
        _productService = productService;
    }

    /// <summary>
    /// Lấy danh sách toàn bộ sản phẩm (Active).
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<Product>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll()
    {
        var result = await _productService.GetAllProductsAsync();
        return Ok(result);
    }

    /// <summary>
    /// Xem chi tiết sản phẩm theo ID.
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(Product), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _productService.GetProductByIdAsync(id);
        if (result == null) return NotFound(new { Message = "Sản phẩm không tồn tại" });
        return Ok(result);
    }

    /// <summary>
    /// Tạo sản phẩm mới (Kèm thuộc tính động JSON).
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(Product), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateProductRequest request)
    {
        try
        {
            var result = await _productService.CreateProductAsync(request);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest(new { Message = ex.Message });
        }
    }

    /// <summary>
    /// Cập nhật nhanh giá bán/giá nhập.
    /// </summary>
    [HttpPatch("{id}/price")]
    public async Task<IActionResult> UpdatePrice(int id, [FromBody] decimal newPrice)
    {
        await _productService.UpdatePriceAsync(id, newPrice, "RETAIL");
        return Ok(new { Message = "Cập nhật giá thành công" });
    }

    /// <summary>
    /// Xem lịch sử biến động giá.
    /// </summary>
    [HttpGet("{id}/price-history")]
    [ProducesResponseType(typeof(List<ProductPriceHistoryDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetPriceHistory(int id)
    {
        var history = await _productService.GetPriceHistoryAsync(id);
        return Ok(history);
    }
    /// <summary>
    /// Xóa sản phẩm (Soft Delete).
    /// </summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            await _productService.DeleteProductAsync(id);
            return Ok(new { Message = "Đã xóa sản phẩm thành công" });
        }
        catch (Exception ex)
        {
            return BadRequest(new { Error = ex.Message });
        }
    }
}