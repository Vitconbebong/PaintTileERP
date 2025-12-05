using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using PaintTileERP.API.Middlewares;
using PaintTileERP.Application.Interfaces;
using PaintTileERP.Infrastructure.Interceptors;
using PaintTileERP.Infrastructure.Persistence;
using PaintTileERP.Infrastructure.Services;
using Serilog;
using System.Text;
using Microsoft.Extensions.Logging;

var builder = WebApplication.CreateBuilder(args);

// 1. Cấu hình Serilog

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp",
        policy =>
        {
            policy.WithOrigins("http://localhost:5173") // Địa chỉ chính xác của Frontend
                  .AllowAnyHeader()  // Cho phép gửi mọi loại Header (như Authorization)
                  .AllowAnyMethod(); // Cho phép mọi phương thức (GET, POST, PUT, DELETE...)
        });
});
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .WriteTo.File("Logs/log-.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();
builder.Host.UseSerilog();

// ==========================================
// 2. ĐĂNG KÝ SERVICES (DEPENDENCY INJECTION)
// ==========================================

// A. Đăng ký HttpContextAccessor (KHẮC PHỤC LỖI AGGREGATEEXCEPTION)
builder.Services.AddHttpContextAccessor();

// B. Đăng ký Interceptor (Phải có IHttpContextAccessor để hoạt động)
builder.Services.AddScoped<AuditableEntityInterceptor>();

// C. Kết nối Database (Có gắn Interceptor để Audit Log)
builder.Services.AddDbContext<PaintTileDbContext>((sp, options) =>
{
    var interceptor = sp.GetRequiredService<AuditableEntityInterceptor>();
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
           .AddInterceptors(interceptor);
});

// D. Đăng ký Services Nghiệp vụ (Gồm các Services dùng IHttpContextAccessor: AuthService)
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IUnitConversionService, UnitConversionService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<IInventoryService, InventoryService>();
builder.Services.AddScoped<IExcelService, ExcelService>();
builder.Services.AddScoped<IReportService, ReportService>();
builder.Services.AddScoped<IMasterDataService, MasterDataService>();
builder.Services.AddScoped<IFinanceService, FinanceService>();
builder.Services.AddScoped<IReturnService, ReturnService>();
builder.Services.AddScoped<IPurchaseService, PurchaseService>();
builder.Services.AddScoped<ICmsService, CmsService>();
builder.Services.AddScoped<IStorefrontService, StorefrontService>();
builder.Services.AddScoped<IPromotionService, PromotionService>();
builder.Services.AddScoped<IBulkService, BulkService>();
builder.Services.AddScoped<IAiService, AiService>();


// ==========================================
// 3. CẤU HÌNH BẢO MẬT (JWT)
// ==========================================

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"] ?? throw new InvalidOperationException("JWT Key is missing")))
    };
});

// ==========================================
// 4. CẤU HÌNH SWAGGER
// ==========================================

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        // Bỏ qua lỗi vòng lặp tham chiếu (Product -> Category -> Products)
        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    });
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "PaintTileERP API", Version = "v1" });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "Nhập token vào ô bên dưới (VD: Bearer eyJhbGci...)",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement()
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                },
                Scheme = "oauth2",
                Name = "Bearer",
                In = ParameterLocation.Header,
            },
            new List<string>()
        }
    });
});

// Check Health
builder.Services.AddHealthChecks()
    .AddSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")!);

var app = builder.Build();

// ==========================================
// 5. PIPELINE REQUEST
// ==========================================

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Middleware xử lý lỗi toàn cục (Global Exception Handler)
app.UseMiddleware<GlobalExceptionMiddleware>();

app.UseSerilogRequestLogging();
app.UseHttpsRedirection();
app.UseCors("AllowReactApp");

app.UseAuthentication();
app.UseAuthorization();

app.MapHealthChecks("/health");
app.MapControllers();

// Tự động Seed Data khi khởi động
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<PaintTileDbContext>();
        DbInitializer.Initialize(context);
    }
    catch (Exception ex)
    {
        Log.Error(ex, "Lỗi khi khởi tạo Database (Seed Data)");
    }
}

app.Run();