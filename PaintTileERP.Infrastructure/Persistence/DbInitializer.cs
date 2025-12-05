using Microsoft.EntityFrameworkCore;
using PaintTileERP.Domain.Entities;

namespace PaintTileERP.Infrastructure.Persistence;

public static class DbInitializer
{
    public static void Initialize(PaintTileDbContext context)
    {
        // Đảm bảo DB đã được tạo
        context.Database.EnsureCreated();

        // 1. Seed Units (Đơn vị tính)
        if (!context.Units.Any())
        {
            context.Units.AddRange(new Unit[]
            {
                new Unit { UnitName = "Hộp", Description = "Đơn vị gạch" },
                new Unit { UnitName = "m2", Description = "Diện tích" },
                new Unit { UnitName = "Viên", Description = "Gạch lẻ" },
                new Unit { UnitName = "Thùng 18L", Description = "Sơn lớn" },
                new Unit { UnitName = "Lon 5L", Description = "Sơn nhỏ" },
                new Unit { UnitName = "Kg", Description = "Bột bả" }
            });
            context.SaveChanges();
        }

        // 2. Seed Categories (Danh mục)
        if (!context.Categories.Any())
        {
            context.Categories.AddRange(new Category[]
            {
                new Category { CategoryName = "Gạch lát nền", Slug = "gach-lat-nen" },
                new Category { CategoryName = "Gạch ốp tường", Slug = "gach-op-tuong" },
                new Category { CategoryName = "Sơn nội thất", Slug = "son-noi-that" },
                new Category { CategoryName = "Sơn ngoại thất", Slug = "son-ngoai-that" },
                new Category { CategoryName = "Thiết bị vệ sinh", Slug = "thiet-bi-ve-sinh" }
            });
            context.SaveChanges();
        }

        // 3. Seed Warehouses (Kho hàng) - QUAN TRỌNG
        if (!context.Warehouses.Any())
        {
            context.Warehouses.AddRange(new Warehouse[]
            {
                new Warehouse { WarehouseName = "Kho Tổng (Hà Nội)", Address = "123 Đường Láng", IsDeleted = false },
                new Warehouse { WarehouseName = "Kho Hàng Lỗi (Chờ xử lý)", Address = "Khu vực cách ly", IsDeleted = false }
            });
            context.SaveChanges();
        }

        // 4. Seed Roles (Vai trò) - QUAN TRỌNG CHO AUTH
        if (!context.Roles.Any())
        {
            context.Roles.AddRange(new Role[]
            {
                new Role { RoleName = "Admin", Description = "Quản trị viên toàn quyền" },
                new Role { RoleName = "Staff", Description = "Nhân viên bán hàng" },
                new Role { RoleName = "Warehouse", Description = "Thủ kho" }
            });
            context.SaveChanges();
        }

        // 5. Seed Users (Tài khoản Admin mặc định) - QUAN TRỌNG ĐỂ LOGIN
        if (!context.Users.Any())
        {
            var adminRole = context.Roles.FirstOrDefault(r => r.RoleName == "Admin");
            if (adminRole != null)
            {
                context.Users.Add(new User
                {
                    Username = "admin",
                    // Pass: 123456 (Lưu ý: Thực tế cần Hash, đây là demo thô để test)
                    PasswordHash = "123456",
                    FullName = "Super Admin",
                    RoleId = adminRole.Id,
                    IsActive = true
                });
                context.SaveChanges();
            }
        }

        // 6. Seed Suppliers (Nhà cung cấp)
        if (!context.Suppliers.Any())
        {
            context.Suppliers.AddRange(new Supplier[]
            {
                new Supplier { SupplierName = "Nhà Máy Gạch Đồng Tâm", ContactPhone = "0909123456", TaxCode = "0101234567" },
                new Supplier { SupplierName = "Nhà Phân Phối Sơn Jotun", ContactPhone = "0988777666", TaxCode = "0209876543" }
            });
            context.SaveChanges();
        }

        // 7. Seed Brands (Thương hiệu)
        if (!context.Brands.Any())
        {
            context.Brands.AddRange(new Brand[]
            {
                new Brand { BrandName = "Đồng Tâm", Origin = "Việt Nam" },
                new Brand { BrandName = "Jotun", Origin = "Na Uy" },
                new Brand { BrandName = "Viglacera", Origin = "Việt Nam" }
            });
            context.SaveChanges();
        }
    }
}