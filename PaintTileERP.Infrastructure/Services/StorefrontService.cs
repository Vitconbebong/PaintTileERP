using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using PaintTileERP.Application.DTOs.Auth;
using PaintTileERP.Application.DTOs.Storefront;
using PaintTileERP.Application.Interfaces;
using PaintTileERP.Domain.Entities;
using PaintTileERP.Infrastructure.Persistence;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace PaintTileERP.Infrastructure.Services;

public class StorefrontService : IStorefrontService
{
    private readonly PaintTileDbContext _context;
    private readonly IConfiguration _config;

    public StorefrontService(PaintTileDbContext context, IConfiguration config)
    {
        _context = context;
        _config = config;
    }

    // --- 1. SẢN PHẨM ---
    public async Task<List<ProductCardDto>> GetProductsAsync(ProductFilterRequest request)
    {
        var query = _context.Products
            .Include(p => p.BaseUnit)
            .Include(p => p.Category)
            .Where(p => p.IsActive == true && p.IsDeleted == false)
            .AsNoTracking();

        if (!string.IsNullOrEmpty(request.Keyword))
            query = query.Where(p => p.ProductName.Contains(request.Keyword) || p.Sku.Contains(request.Keyword));

        if (request.CategoryId.HasValue)
            query = query.Where(p => p.CategoryId == request.CategoryId);

        if (request.BrandId.HasValue)
            query = query.Where(p => p.BrandId == request.BrandId);

        if (request.MinPrice.HasValue)
            query = query.Where(p => p.RetailPrice >= request.MinPrice);

        if (request.MaxPrice.HasValue)
            query = query.Where(p => p.RetailPrice <= request.MaxPrice);

        var products = await query
            .OrderByDescending(p => p.CreatedDate)
            .Skip((request.PageIndex - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(p => new ProductCardDto
            {
                Id = p.Id,
                Name = p.ProductName,
                Sku = p.Sku,
                Image = p.ImageThumbnail ?? "",
                Price = p.RetailPrice ?? 0,
                UnitName = p.BaseUnit.UnitName,
                CategoryName = p.Category!.CategoryName
            })
            .ToListAsync();

        return products;
    }

    public async Task<ProductCardDto?> GetProductDetailAsync(int id)
    {
        var p = await _context.Products
            .Include(x => x.BaseUnit)
            .Include(x => x.Category)
            .FirstOrDefaultAsync(x => x.Id == id && x.IsActive == true);

        if (p == null) return null;

        return new ProductCardDto
        {
            Id = p.Id,
            Name = p.ProductName,
            Sku = p.Sku,
            Image = p.ImageThumbnail ?? "",
            Price = p.RetailPrice ?? 0,
            UnitName = p.BaseUnit.UnitName,
            CategoryName = p.Category?.CategoryName ?? ""
        };
    }

    // --- 2. GIỎ HÀNG ---
    public async Task AddToCartAsync(AddToCartRequest request)
    {
        // Tìm xem SP đã có trong giỏ chưa
        var cartItem = await _context.Carts
            .FirstOrDefaultAsync(c => c.ProductId == request.ProductId &&
                ((request.CustomerId.HasValue && c.CustomerId == request.CustomerId) ||
                 (!request.CustomerId.HasValue && c.CookieId == request.CookieId)));

        if (cartItem != null)
        {
            // Fix lỗi decimal? cộng dồn
            cartItem.Quantity = (cartItem.Quantity ?? 0) + request.Quantity;
        }
        else
        {
            _context.Carts.Add(new Cart
            {
                ProductId = request.ProductId,
                CustomerId = request.CustomerId,
                CookieId = request.CookieId,
                Quantity = request.Quantity,
                CreatedDate = DateTime.Now
            });
        }
        await _context.SaveChangesAsync();
    }

    public async Task<List<CartItemDto>> GetCartAsync(string? cookieId, int? customerId)
    {
        // Fix lỗi ép kiểu int?
        return await _context.Carts
            .Include(c => c.Product)
            .Where(c => (customerId.HasValue && c.CustomerId == customerId) ||
                        (!customerId.HasValue && c.CookieId == cookieId))
            .Select(c => new CartItemDto
            {
                ProductId = c.ProductId,
                ProductName = c.Product!.ProductName,
                ProductImage = c.Product.ImageThumbnail ?? "",
                Quantity = c.Quantity ?? 0,
                UnitPrice = c.Product.RetailPrice ?? 0,
                Total = (c.Quantity ?? 0) * (c.Product.RetailPrice ?? 0)
            })
            .ToListAsync();
    }

    public async Task RemoveFromCartAsync(int productId, string? cookieId, int? customerId)
    {
        var item = await _context.Carts
             .FirstOrDefaultAsync(c => c.ProductId == productId &&
                ((customerId.HasValue && c.CustomerId == customerId) ||
                 (!customerId.HasValue && c.CookieId == cookieId)));

        if (item != null)
        {
            _context.Carts.Remove(item);
            await _context.SaveChangesAsync();
        }
    }

    // --- 3. AUTH CUSTOMER ---
    public async Task<AuthResponse> LoginAsync(CustomerLoginRequest request)
    {
        // Lưu ý: PasswordHash trong DB V3 là plain text (nếu chưa hash). 
        // Thực tế nên dùng BCrypt.Verify(request.Password, c.PasswordHash)
        var customer = await _context.Customers
            .FirstOrDefaultAsync(c => c.PhoneNumber == request.PhoneNumber);

        if (customer == null || customer.PasswordHash != request.Password)
            throw new Exception("Sai số điện thoại hoặc mật khẩu");

        return GenerateCustomerToken(customer);
    }

    public async Task<AuthResponse> RegisterAsync(CustomerRegisterRequest request)
    {
        if (await _context.Customers.AnyAsync(c => c.PhoneNumber == request.PhoneNumber))
            throw new Exception("Số điện thoại này đã được sử dụng");

        var customer = new Customer
        {
            FullName = request.FullName,
            PhoneNumber = request.PhoneNumber,
            PasswordHash = request.Password, // TODO: Hash password
            Address = request.Address,
            CustomerType = "LE",
            MemberLevel = "BRONZE",
            LoyaltyPoints = 0,
            IsDeleted = false
        };

        _context.Customers.Add(customer);
        await _context.SaveChangesAsync();

        return GenerateCustomerToken(customer);
    }

    private AuthResponse GenerateCustomerToken(Customer customer)
    {
        var keyStr = _config["Jwt:Key"];
        if (string.IsNullOrEmpty(keyStr)) throw new Exception("JWT Key missing");

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(keyStr));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, customer.Id.ToString()),
            new Claim(ClaimTypes.Name, customer.PhoneNumber ?? ""),
            new Claim(ClaimTypes.GivenName, customer.FullName),
            new Claim(ClaimTypes.Role, "Customer")
        };

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.Now.AddDays(30), // Login khách hàng giữ lâu hơn
            signingCredentials: creds
        );

        return new AuthResponse
        {
            Token = new JwtSecurityTokenHandler().WriteToken(token),
            FullName = customer.FullName,
            Role = "Customer"
        };
    }
}