using System.ComponentModel.DataAnnotations;

namespace PaintTileERP.Application.DTOs.Cms;

public class CreateBannerRequest
{
    [Required(ErrorMessage = "Tiêu đề không được để trống")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Link ảnh không được để trống")]
    public string ImageUrl { get; set; } = string.Empty;

    public string LinkUrl { get; set; } = string.Empty;
    public int SortOrder { get; set; }
    public bool IsActive { get; set; } = true;
}

public class CreateBlogPostRequest
{
    [Required(ErrorMessage = "Tiêu đề bài viết không được để trống")]
    public string Title { get; set; } = string.Empty;

    public string Summary { get; set; } = string.Empty;

    [Required(ErrorMessage = "Nội dung bài viết không được để trống")]
    public string Content { get; set; } = string.Empty;

    public string Thumbnail { get; set; } = string.Empty;
    public bool IsPublished { get; set; } = true;
}

public class CreateGalleryRequest
{
    [Required(ErrorMessage = "Tên bộ sưu tập không được để trống")]
    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    [MinLength(1, ErrorMessage = "Phải có ít nhất 1 ảnh")]
    public List<string> Images { get; set; } = new();
}