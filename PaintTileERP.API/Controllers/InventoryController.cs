using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PaintTileERP.Application.DTOs.Inventory;
using PaintTileERP.Application.Interfaces;

namespace PaintTileERP.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class InventoryController : ControllerBase
{
    private readonly IInventoryService _inventoryService;

    public InventoryController(IInventoryService inventoryService)
    {
        _inventoryService = inventoryService;
    }

    /// <summary>
    /// Nhập kho trực tiếp (Không qua PO).
    /// </summary>
    [HttpPost("import")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ImportStock([FromBody] ImportStockRequest request)
    {
        try
        {
            string receiptCode = await _inventoryService.ImportStockAsync(request);
            return Ok(new { Message = "Nhập kho thành công", ReceiptCode = receiptCode });
        }
        catch (Exception ex)
        {
            return BadRequest(new { Error = ex.Message });
        }
    }

    /// <summary>
    /// Xem danh sách Lô (Batch) của một sản phẩm.
    /// </summary>
    [HttpGet("batches/{productId}")]
    public async Task<IActionResult> GetBatches(int productId)
    {
        var batches = await _inventoryService.GetBatchesByProductAsync(productId);
        return Ok(batches);
    }
}