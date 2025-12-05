using System.ComponentModel.DataAnnotations;

namespace PaintTileERP.Application.DTOs.Ai;

public class ChatRequest
{
    [Required(ErrorMessage = "Nội dung tin nhắn không được để trống")]
    public string UserMessage { get; set; } = string.Empty;

    public string? CustomerId { get; set; } // Context khách hàng
}

public class ChatResponse
{
    public string BotReply { get; set; } = string.Empty;
    public List<string> Sources { get; set; } = new();
}