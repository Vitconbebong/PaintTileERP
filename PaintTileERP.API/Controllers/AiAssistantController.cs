using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PaintTileERP.Application.DTOs.Ai;
using PaintTileERP.Application.Interfaces;

namespace PaintTileERP.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AiAssistantController : ControllerBase
{
    private readonly IAiService _aiService;

    public AiAssistantController(IAiService aiService)
    {
        _aiService = aiService;
    }

    /// <summary>
    /// Chat với Bot tư vấn sản phẩm (Public hoặc yêu cầu Token tùy chính sách).
    /// </summary>
    [HttpPost("chat")]
    [ProducesResponseType(typeof(ChatResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> Chat([FromBody] ChatRequest request)
    {
        try
        {
            var response = await _aiService.ChatAsync(request);
            return Ok(response);
        }
        catch (Exception ex)
        {
            return BadRequest(new { Error = ex.Message });
        }
    }

    /// <summary>
    /// Đồng bộ dữ liệu Sản phẩm vào Vector DB (Admin Only).
    /// Tác vụ này tốn phí OpenAI, chỉ chạy khi cần thiết.
    /// </summary>
    [HttpPost("sync")]
    [Authorize(Roles = "Admin")] // Đã khóa quyền Admin
    public async Task<IActionResult> SyncData()
    {
        try
        {
            await _aiService.SyncKnowledgeBaseAsync();
            return Ok(new { Message = "Đã đồng bộ dữ liệu AI thành công." });
        }
        catch (Exception ex)
        {
            return BadRequest(new { Error = ex.Message });
        }
    }
}