using System.ComponentModel.DataAnnotations;

namespace PaintTileERP.Application.DTOs.Storefront;

public class ProductFilterRequest
{
    public string? Keyword { get; set; }
    public int? CategoryId { get; set; }
    public int? BrandId { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public int PageIndex { get; set; } = 1;
    public int PageSize { get; set; } = 12;
}

public class ProductCardDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public string Image { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string UnitName { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
}

public class AddToCartRequest
{
    public string? CookieId { get; set; }
    public int? CustomerId { get; set; }

    [Required]
    public int ProductId { get; set; }

    [Range(0.0001, double.MaxValue, ErrorMessage = "Số lượng mua phải lớn hơn 0")]
    public decimal Quantity { get; set; }
}

public class CartItemDto
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string ProductImage { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal Total { get; set; }
}

public class CustomerRegisterRequest
{
    [Required(ErrorMessage = "Họ tên bắt buộc")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "SĐT bắt buộc")]
    [Phone(ErrorMessage = "SĐT không hợp lệ")]
    public string PhoneNumber { get; set; } = string.Empty;

    [Required]
    [MinLength(6, ErrorMessage = "Mật khẩu tối thiểu 6 ký tự")]
    public string Password { get; set; } = string.Empty;

    public string Address { get; set; } = string.Empty;
}

public class CustomerLoginRequest
{
    [Required]
    public string PhoneNumber { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;
}