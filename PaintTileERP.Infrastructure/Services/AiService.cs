using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using OpenAI;
using OpenAI.Embeddings;
using OpenAI.Chat;
using PaintTileERP.Application.DTOs.Ai;
using PaintTileERP.Application.Interfaces;
using PaintTileERP.Domain.Entities;
using PaintTileERP.Infrastructure.Persistence;
using System.ClientModel;
using System.Text.Json;

namespace PaintTileERP.Infrastructure.Services;

public class AiService : IAiService
{
    private readonly PaintTileDbContext _context;
    private readonly string _apiKey;
    // OpenAIClient mới (Version 2.0.0 trở lên)
    private readonly OpenAIClient? _openAiClient;

    public AiService(PaintTileDbContext context, IConfiguration config)
    {
        _context = context;
        _apiKey = config["OpenAi:ApiKey"] ?? "";
        if (!string.IsNullOrEmpty(_apiKey))
        {
            _openAiClient = new OpenAIClient(new ApiKeyCredential(_apiKey));
        }
    }

    public async Task SyncKnowledgeBaseAsync()
    {
        if (string.IsNullOrEmpty(_apiKey) || _openAiClient == null) return; // Bỏ qua nếu ko có key hoặc client null

        // 1. Lấy sản phẩm cần sync
        var products = await _context.Products
            .Include(p => p.Category)
            .Where(p => p.IsActive == true && p.IsDeleted == false)
            .AsNoTracking()
            .ToListAsync();

        var embeddingClient = _openAiClient.GetEmbeddingClient("text-embedding-3-small");

        foreach (var p in products)
        {
            // Nội dung cần vector hóa
            string content = $"Sản phẩm: {p.ProductName}. Mã: {p.Sku}. " +
                             $"Danh mục: {p.Category?.CategoryName}. " +
                             $"Giá lẻ: {p.RetailPrice:N0}. Giá sỉ: {p.WholesalePrice:N0}.";

            // Kiểm tra DB
            var existingKb = await _context.BotKnowledgeBase
                .FirstOrDefaultAsync(k => k.SourceType == "PRODUCT" && k.SourceId == p.Id);

            // Nếu nội dung thay đổi hoặc chưa có -> Gọi OpenAI
            if (existingKb == null || existingKb.Answer != content)
            {
                try
                {
                    OpenAIEmbedding embedding = await embeddingClient.GenerateEmbeddingAsync(content);
                    // Chuyển vector thành mảng float[]
                    ReadOnlyMemory<float> vectorSpan = embedding.ToFloats();
                    float[] vector = vectorSpan.ToArray();

                    if (existingKb == null)
                    {
                        existingKb = new BotKnowledgeBase
                        {
                            Topic = "Sản phẩm",
                            Question = p.ProductName,
                            SourceType = "PRODUCT",
                            SourceId = p.Id,
                            IsActive = true
                        };
                        _context.BotKnowledgeBase.Add(existingKb);
                    }

                    existingKb.Answer = content;
                    existingKb.EmbeddingVector = JsonSerializer.Serialize(vector);
                }
                catch { /* Bỏ qua lỗi API nếu hết quota */ }
            }
        }

        await _context.SaveChangesAsync();
    }

    public async Task<ChatResponse> ChatAsync(ChatRequest request)
    {
        if (string.IsNullOrEmpty(_apiKey) || _openAiClient == null)
            return new ChatResponse { BotReply = "Chưa cấu hình OpenAI Key." };

        // 1. Vector hóa câu hỏi
        var embeddingClient = _openAiClient.GetEmbeddingClient("text-embedding-3-small");
        OpenAIEmbedding queryEmbedding = await embeddingClient.GenerateEmbeddingAsync(request.UserMessage);
        float[] queryVector = queryEmbedding.ToFloats().ToArray();

        // 2. Lấy toàn bộ vector từ DB (Lưu ý: DB nhỏ thì OK, lớn phải dùng Vector DB)
        var allDocs = await _context.BotKnowledgeBase
            .Where(k => k.IsActive == true && k.EmbeddingVector != null)
            .Select(k => new { k.Answer, k.EmbeddingVector })
            .ToListAsync();

        // 3. Tính toán Cosine Similarity trong RAM
        var candidates = allDocs
            .Select(doc => new
            {
                doc.Answer,
                Score = CosineSimilarity(queryVector, JsonSerializer.Deserialize<float[]>(doc.EmbeddingVector!)!)
            })
            .OrderByDescending(x => x.Score)
            .Take(3) // Lấy 3 cái giống nhất
            .ToList();

        // 4. Gửi Prompt cho GPT
        string contextText = string.Join("\n\n", candidates.Select(c => c.Answer));
        string systemPrompt = "Bạn là trợ lý bán hàng. Dựa vào thông tin sau để trả lời khách hàng. Nếu không có thông tin, hãy nói không biết.";

        var chatClient = _openAiClient.GetChatClient("gpt-3.5-turbo");

        List<ChatMessage> messages = new()
        {
            new SystemChatMessage(systemPrompt),
            new UserChatMessage($"Thông tin:\n{contextText}\n\nKhách hỏi: {request.UserMessage}")
        };

        ChatCompletion completion = await chatClient.CompleteChatAsync(messages);

        return new ChatResponse
        {
            BotReply = completion.Content[0].Text,
            Sources = candidates.Select(c => c.Answer ?? "").ToList()
        };
    }

    private static double CosineSimilarity(float[] vectorA, float[] vectorB)
    {
        if (vectorA.Length != vectorB.Length) return 0;

        double dotProduct = 0;
        double magnitudeA = 0;
        double magnitudeB = 0;

        for (int i = 0; i < vectorA.Length; i++)
        {
            dotProduct += vectorA[i] * vectorB[i];
            magnitudeA += Math.Pow(vectorA[i], 2);
            magnitudeB += Math.Pow(vectorB[i], 2);
        }

        if (magnitudeA == 0 || magnitudeB == 0) return 0;
        return dotProduct / (Math.Sqrt(magnitudeA) * Math.Sqrt(magnitudeB));
    }
}