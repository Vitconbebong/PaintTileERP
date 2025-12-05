using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PaintTileERP.Domain.Entities;

/// <summary>
/// Cơ sở tri thức cho AI Chatbot (RAG).
/// Lưu trữ các đoạn văn bản và Vector tương ứng để Bot tìm kiếm.
/// </summary>
[Table("BotKnowledgeBase")]
public partial class BotKnowledgeBase
{
    [Key]
    public int Id { get; set; }

    [StringLength(100)]
    public string? Topic { get; set; }

    /// <summary>Câu hỏi mẫu hoặc Tên sản phẩm.</summary>
    [Column(TypeName = "nvarchar(max)")]
    public string? Question { get; set; }

    /// <summary>Nội dung câu trả lời hoặc Thông tin chi tiết sản phẩm.</summary>
    [Column(TypeName = "nvarchar(max)")]
    public string? Answer { get; set; }

    [StringLength(255)]
    public string? Keywords { get; set; }

    public bool? IsActive { get; set; }

    // --- AI VECTOR FIELDS ---

    /// <summary>
    /// Vector Embeddings (Mảng float[] được serialize thành JSON).
    /// </summary>
    [Column(TypeName = "nvarchar(max)")]
    public string? EmbeddingVector { get; set; }

    /// <summary>Nguồn gốc dữ liệu: 'PRODUCT', 'POLICY', 'FAQ'.</summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? SourceType { get; set; }

    /// <summary>ID của bản ghi gốc (Ví dụ: ProductId).</summary>
    public int? SourceId { get; set; }
}