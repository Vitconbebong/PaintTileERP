using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using PaintTileERP.Domain.Entities;

namespace PaintTileERP.Infrastructure.Persistence;

public partial class PaintTileDbContext : DbContext
{
    public PaintTileDbContext()
    {
    }

    public PaintTileDbContext(DbContextOptions<PaintTileDbContext> options)
        : base(options)
    {
    }

    // --- 1. KHAI BÁO DBSET (CÁC BẢNG) ---
    public virtual DbSet<AuditLog> AuditLogs { get; set; }
    public virtual DbSet<Banner> Banners { get; set; }
    public virtual DbSet<BatchColoringRecord> BatchColoringRecords { get; set; }
    public virtual DbSet<BlogPost> BlogPosts { get; set; }
    public virtual DbSet<BotKnowledgeBase> BotKnowledgeBase { get; set; } // Sửa tên số ít cho khớp logic
    public virtual DbSet<Brand> Brands { get; set; }
    public virtual DbSet<Cart> Carts { get; set; }
    public virtual DbSet<CashFlow> CashFlows { get; set; }
    public virtual DbSet<Category> Categories { get; set; }
    public virtual DbSet<Customer> Customers { get; set; }
    public virtual DbSet<CustomerTransaction> CustomerTransactions { get; set; }
    public virtual DbSet<Gallery> Galleries { get; set; }
    public virtual DbSet<GoodsReceipt> GoodsReceipts { get; set; }
    public virtual DbSet<GoodsReceiptDetail> GoodsReceiptDetails { get; set; }
    public virtual DbSet<ImportHistory> ImportHistories { get; set; }
    public virtual DbSet<Inventory> Inventories { get; set; }
    public virtual DbSet<Order> Orders { get; set; }
    public virtual DbSet<OrderDetail> OrderDetails { get; set; }
    public virtual DbSet<PaymentVoucher> PaymentVouchers { get; set; }
    public virtual DbSet<Permission> Permissions { get; set; }
    public virtual DbSet<PriceSnapshot> PriceSnapshots { get; set; }
    public virtual DbSet<Product> Products { get; set; }
    public virtual DbSet<ProductBatch> ProductBatches { get; set; }
    public virtual DbSet<ProductPrice> ProductPrices { get; set; }
    public virtual DbSet<ProductUnitConversion> ProductUnitConversions { get; set; }
    public virtual DbSet<Promotion> Promotions { get; set; }
    public virtual DbSet<PromotionCondition> PromotionConditions { get; set; }
    public virtual DbSet<PromotionRedemption> PromotionRedemptions { get; set; }
    public virtual DbSet<PurchaseOrder> PurchaseOrders { get; set; }
    public virtual DbSet<PurchaseOrderDetail> PurchaseOrderDetails { get; set; }
    public virtual DbSet<Quotation> Quotations { get; set; }
    public virtual DbSet<QuotationDetail> QuotationDetails { get; set; }
    public virtual DbSet<RefreshToken> RefreshTokens { get; set; }
    public virtual DbSet<ReturnDetail> ReturnDetails { get; set; }
    public virtual DbSet<ReturnRequest> ReturnRequests { get; set; }
    public virtual DbSet<Role> Roles { get; set; }
    public virtual DbSet<RolePermission> RolePermissions { get; set; } // Bảng trung gian
    public virtual DbSet<StockReservation> StockReservations { get; set; }
    public virtual DbSet<StockTransaction> StockTransactions { get; set; }
    public virtual DbSet<Supplier> Suppliers { get; set; }
    public virtual DbSet<Unit> Units { get; set; }
    public virtual DbSet<User> Users { get; set; }
    public virtual DbSet<Warehouse> Warehouses { get; set; }

    // --- 2. CẤU HÌNH (FLUENT API) ---
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Cấu hình RolePermission (Explicit Many-to-Many)
        // Đây là cách chuẩn để khớp với Entity RolePermission.cs
        modelBuilder.Entity<RolePermission>(entity =>
        {
            entity.HasKey(e => new { e.RoleId, e.PermissionId }); // Composite Key

            entity.HasOne(d => d.Role)
                .WithMany(p => p.RolePermissions)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RolePermissions_Roles");

            entity.HasOne(d => d.Permission)
                .WithMany(p => p.RolePermissions)
                .HasForeignKey(d => d.PermissionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RolePermissions_Permissions");
        });

        // Cấu hình các bảng khác (Giữ nguyên logic của bạn nhưng dọn dẹp tên Key cho gọn)

        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getdate())");
        });

        modelBuilder.Entity<Banner>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<BatchColoringRecord>(entity =>
        {
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
            entity.HasOne(d => d.BaseBatch).WithMany(p => p.BatchColoringRecords)
                .OnDelete(DeleteBehavior.ClientSetNull);
        });

        modelBuilder.Entity<Brand>(entity =>
        {
            entity.Property(e => e.IsDeleted).HasDefaultValue(false);
        });

        modelBuilder.Entity<CashFlow>(entity =>
        {
            entity.Property(e => e.TransactionDate).HasDefaultValueSql("(getdate())");
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.Property(e => e.IsDeleted).HasDefaultValue(false);
            entity.HasOne(d => d.Parent).WithMany(p => p.InverseParent);
        });

        modelBuilder.Entity<Customer>(entity =>
        {
            entity.Property(e => e.CurrentDebt).HasDefaultValue(0m);
            entity.Property(e => e.IsDeleted).HasDefaultValue(false);
            entity.Property(e => e.LoyaltyPoints).HasDefaultValue(0);
            entity.Property(e => e.MaxDebtLimit).HasDefaultValue(0m);
            entity.Property(e => e.MemberLevel).HasDefaultValue("BRONZE");
        });

        modelBuilder.Entity<CustomerTransaction>(entity =>
        {
            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getdate())");
            entity.HasOne(d => d.Customer).WithMany(p => p.CustomerTransactions)
                .OnDelete(DeleteBehavior.ClientSetNull);
        });

        modelBuilder.Entity<GoodsReceipt>(entity =>
        {
            entity.Property(e => e.ReceivedDate).HasDefaultValueSql("(getdate())");
            // Mapping quan hệ Details (Quan trọng)
            entity.HasMany(d => d.Details).WithOne(p => p.GoodsReceipt)
                  .HasForeignKey(d => d.GoodsReceiptId);
        });

        modelBuilder.Entity<Inventory>(entity =>
        {
            entity.Property(e => e.Quantity).HasDefaultValue(0m);
            entity.Property(e => e.RowVersion).IsRowVersion().IsConcurrencyToken();
            entity.HasOne(d => d.Product).WithMany(p => p.Inventories).OnDelete(DeleteBehavior.ClientSetNull);
            entity.HasOne(d => d.Warehouse).WithMany(p => p.Inventories).OnDelete(DeleteBehavior.ClientSetNull);
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.Property(e => e.DiscountAmount).HasDefaultValue(0m);
            entity.Property(e => e.IsDeleted).HasDefaultValue(false);
            entity.Property(e => e.OrderDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.PaidAmount).HasDefaultValue(0m);
            entity.Property(e => e.RemainingAmount).HasDefaultValue(0m);
            entity.Property(e => e.RowVersion).IsRowVersion().IsConcurrencyToken();
            entity.Property(e => e.TaxAmount).HasDefaultValue(0m);
            entity.HasOne(d => d.Customer).WithMany(p => p.Orders).OnDelete(DeleteBehavior.ClientSetNull);
            // Mapping quan hệ Details
            entity.HasMany(d => d.OrderDetails).WithOne(p => p.Order).HasForeignKey(d => d.OrderId);
        });

        modelBuilder.Entity<OrderDetail>(entity =>
        {
            entity.Property(e => e.Discount).HasDefaultValue(0m);
            entity.HasOne(d => d.Order).WithMany(p => p.OrderDetails).OnDelete(DeleteBehavior.ClientSetNull);
            entity.HasOne(d => d.Product).WithMany(p => p.OrderDetails).OnDelete(DeleteBehavior.ClientSetNull);
            entity.HasOne(d => d.Unit).WithMany(p => p.OrderDetails).OnDelete(DeleteBehavior.ClientSetNull);
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.ImportPrice).HasDefaultValue(0m);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.IsDeleted).HasDefaultValue(false);
            entity.Property(e => e.RetailPrice).HasDefaultValue(0m);
            entity.Property(e => e.WholesalePrice).HasDefaultValue(0m);
            entity.Property(e => e.RowVersion).IsRowVersion().IsConcurrencyToken();
            entity.HasOne(d => d.BaseUnit).WithMany(p => p.Products).OnDelete(DeleteBehavior.ClientSetNull);
        });

        modelBuilder.Entity<ProductBatch>(entity =>
        {
            entity.Property(e => e.IsDeleted).HasDefaultValue(false);
            entity.HasOne(d => d.Product).WithMany(p => p.ProductBatches).OnDelete(DeleteBehavior.ClientSetNull);
        });

        modelBuilder.Entity<ProductPrice>(entity =>
        {
            entity.Property(e => e.EffectiveFrom).HasDefaultValueSql("(getdate())");
            entity.HasOne(d => d.Product).WithMany(p => p.ProductPrices).OnDelete(DeleteBehavior.ClientSetNull);
        });

        modelBuilder.Entity<ProductUnitConversion>(entity =>
        {
            entity.Property(e => e.IsBase).HasDefaultValue(false);
            entity.HasOne(d => d.FromUnit).WithMany(p => p.ProductUnitConversionFromUnits).OnDelete(DeleteBehavior.ClientSetNull);
            entity.HasOne(d => d.Product).WithMany(p => p.ProductUnitConversions).OnDelete(DeleteBehavior.ClientSetNull);
            entity.HasOne(d => d.ToUnit).WithMany(p => p.ProductUnitConversionToUnits).OnDelete(DeleteBehavior.ClientSetNull);
        });

        modelBuilder.Entity<Promotion>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<PurchaseOrder>(entity =>
        {
            entity.Property(e => e.IsDeleted).HasDefaultValue(false);
            // Mapping quan hệ Details
            entity.HasMany(d => d.Details).WithOne(p => p.PurchaseOrder).HasForeignKey(d => d.PurchaseOrderId);
        });

        modelBuilder.Entity<PurchaseOrderDetail>(entity =>
        {
            entity.Property(e => e.QuantityReceived).HasDefaultValue(0m);
        });

        modelBuilder.Entity<Quotation>(entity =>
        {
            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Status).HasDefaultValue("DRAFT");
        });

        modelBuilder.Entity<RefreshToken>(entity =>
        {
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
            entity.HasOne(d => d.User).WithMany(p => p.RefreshTokens).OnDelete(DeleteBehavior.ClientSetNull);
        });

        modelBuilder.Entity<StockReservation>(entity =>
        {
            entity.Property(e => e.ReservedAt).HasDefaultValueSql("(getdate())");
            entity.HasOne(d => d.Product).WithMany(p => p.StockReservations).OnDelete(DeleteBehavior.ClientSetNull);
            entity.HasOne(d => d.Warehouse).WithMany(p => p.StockReservations).OnDelete(DeleteBehavior.ClientSetNull);
        });

        modelBuilder.Entity<StockTransaction>(entity =>
        {
            entity.Property(e => e.TransactionDate).HasDefaultValueSql("(getdate())");
        });

        modelBuilder.Entity<Supplier>(entity =>
        {
            entity.Property(e => e.CurrentDebt).HasDefaultValue(0m);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.IsDeleted).HasDefaultValue(false);
        });

        modelBuilder.Entity<Unit>(entity =>
        {
            entity.Property(e => e.IsDeleted).HasDefaultValue(false);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<Warehouse>(entity =>
        {
            entity.Property(e => e.IsDeleted).HasDefaultValue(false);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}