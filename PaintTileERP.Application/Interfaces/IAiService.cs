using PaintTileERP.Application.DTOs.Ai;

namespace PaintTileERP.Application.Interfaces;

public interface IAiService
{
    // Hàm này chạy định kỳ: Quét SP/Chính sách -> Tạo Vector -> Lưu DB
    Task SyncKnowledgeBaseAsync();

    // Hàm chat với khách
    Task<ChatResponse> ChatAsync(ChatRequest request);
}