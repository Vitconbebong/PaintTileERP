using Microsoft.EntityFrameworkCore;
using PaintTileERP.Application.DTOs.Cms;
using PaintTileERP.Application.Interfaces;
using PaintTileERP.Domain.Entities;
using PaintTileERP.Infrastructure.Persistence;
using System.Text.Json;
using System.Text.RegularExpressions; // Dùng để tạo Slug

namespace PaintTileERP.Infrastructure.Services;

public class CmsService : ICmsService
{
    private readonly PaintTileDbContext _context;

    public CmsService(PaintTileDbContext context)
    {
        _context = context;
    }

    // --- BANNER ---
    public async Task<List<Banner>> GetBannersAsync()
    {
        return await _context.Banners
            .Where(b => b.IsActive == true)
            .OrderBy(b => b.SortOrder)
            .ToListAsync();
    }

    public async Task<Banner> CreateBannerAsync(CreateBannerRequest request)
    {
        var banner = new Banner
        {
            Title = request.Title,
            ImageUrl = request.ImageUrl,
            LinkUrl = request.LinkUrl,
            SortOrder = request.SortOrder,
            IsActive = request.IsActive,
            Position = "HOME_TOP" // Mặc định
        };
        _context.Banners.Add(banner);
        await _context.SaveChangesAsync();
        return banner;
    }

    // --- BLOG ---
    public async Task<List<BlogPost>> GetPostsAsync()
    {
        return await _context.BlogPosts
            .Where(p => p.IsPublished == true)
            .OrderByDescending(p => p.PublishedDate)
            .ToListAsync();
    }

    public async Task<BlogPost?> GetPostDetailAsync(int id)
    {
        return await _context.BlogPosts.FindAsync(id);
    }

    public async Task<BlogPost> CreatePostAsync(CreateBlogPostRequest request)
    {
        var post = new BlogPost
        {
            Title = request.Title,
            Slug = GenerateSlug(request.Title), // Tự sinh URL thân thiện
            Summary = request.Summary,
            Content = request.Content,
            Thumbnail = request.Thumbnail,
            IsPublished = request.IsPublished,
            PublishedDate = DateTime.Now
        };
        _context.BlogPosts.Add(post);
        await _context.SaveChangesAsync();
        return post;
    }

    // --- GALLERY ---
    public async Task<List<Gallery>> GetGalleriesAsync()
    {
        return await _context.Galleries.ToListAsync();
    }

    public async Task<Gallery> CreateGalleryAsync(CreateGalleryRequest request)
    {
        var gallery = new Gallery
        {
            Title = request.Title,
            Description = request.Description,
            ImageUrls = JsonSerializer.Serialize(request.Images) // Lưu mảng thành chuỗi JSON
        };
        _context.Galleries.Add(gallery);
        await _context.SaveChangesAsync();
        return gallery;
    }

    // Helper: Tạo Slug từ Tiêu đề (Ví dụ: "Sơn Nhà Đẹp" -> "son-nha-dep")
    private string GenerateSlug(string phrase)
    {
        string str = phrase.ToLower();
        // Xóa dấu tiếng Việt (Code đơn giản hóa, thực tế cần hàm Unsign đầy đủ)
        str = Regex.Replace(str, @"[^a-z0-9\s-]", "");
        str = Regex.Replace(str, @"\s+", " ").Trim();
        str = Regex.Replace(str, @"\s", "-");
        return str + "-" + DateTime.Now.Ticks; // Thêm tick để tránh trùng
    }
}