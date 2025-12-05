using PaintTileERP.Application.DTOs.Cms;
using PaintTileERP.Domain.Entities;

namespace PaintTileERP.Application.Interfaces;

public interface ICmsService
{
    // Banner
    Task<List<Banner>> GetBannersAsync();
    Task<Banner> CreateBannerAsync(CreateBannerRequest request);

    // Blog
    Task<List<BlogPost>> GetPostsAsync();
    Task<BlogPost?> GetPostDetailAsync(int id);
    Task<BlogPost> CreatePostAsync(CreateBlogPostRequest request);

    // Gallery
    Task<List<Gallery>> GetGalleriesAsync();
    Task<Gallery> CreateGalleryAsync(CreateGalleryRequest request);
}