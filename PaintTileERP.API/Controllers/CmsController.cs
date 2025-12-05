using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PaintTileERP.Application.DTOs.Cms;
using PaintTileERP.Application.Interfaces;

namespace PaintTileERP.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CmsController : ControllerBase
{
    private readonly ICmsService _service;

    public CmsController(ICmsService service)
    {
        _service = service;
    }

    // --- BANNER ---

    /// <summary>
    /// Lấy danh sách Banner đang hoạt động.
    /// </summary>
    [HttpGet("banners")]
    [ProducesResponseType(typeof(List<Domain.Entities.Banner>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetBanners() => Ok(await _service.GetBannersAsync());

    /// <summary>
    /// Tạo Banner mới (Admin Only).
    /// </summary>
    [HttpPost("banners")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> CreateBanner([FromBody] CreateBannerRequest req)
    {
        var res = await _service.CreateBannerAsync(req);
        return Ok(res);
    }

    // --- BLOG ---

    /// <summary>
    /// Lấy danh sách bài viết tin tức.
    /// </summary>
    [HttpGet("posts")]
    [ProducesResponseType(typeof(List<Domain.Entities.BlogPost>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetPosts() => Ok(await _service.GetPostsAsync());

    /// <summary>
    /// Xem chi tiết bài viết.
    /// </summary>
    [HttpGet("posts/{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetPostDetail(int id)
    {
        var post = await _service.GetPostDetailAsync(id);
        return post != null ? Ok(post) : NotFound(new { Message = "Bài viết không tồn tại" });
    }

    /// <summary>
    /// Viết bài mới (Admin/Staff).
    /// </summary>
    [HttpPost("posts")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> CreatePost([FromBody] CreateBlogPostRequest req)
    {
        var res = await _service.CreatePostAsync(req);
        return Ok(res);
    }

    // --- GALLERY ---

    /// <summary>
    /// Lấy danh sách bộ sưu tập ảnh.
    /// </summary>
    [HttpGet("galleries")]
    [ProducesResponseType(typeof(List<Domain.Entities.Gallery>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetGalleries() => Ok(await _service.GetGalleriesAsync());

    /// <summary>
    /// Tạo bộ sưu tập mới (Admin Only).
    /// </summary>
    [HttpPost("galleries")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> CreateGallery([FromBody] CreateGalleryRequest req)
    {
        var res = await _service.CreateGalleryAsync(req);
        return Ok(res);
    }
}