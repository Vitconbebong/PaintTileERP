using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using PaintTileERP.Domain.Entities;
using System.Security.Claims;
using System.Text.Json;

namespace PaintTileERP.Infrastructure.Interceptors;

public class AuditableEntityInterceptor : SaveChangesInterceptor
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public AuditableEntityInterceptor(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        var context = eventData.Context;
        if (context == null) return await base.SavingChangesAsync(eventData, result, cancellationToken);

        // 1. Lấy User ID từ Token (Claims)
        int? currentUserId = null;
        var userClaim = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier);

        if (userClaim != null && int.TryParse(userClaim.Value, out int parsedId))
        {
            currentUserId = parsedId;
        }

        // --- SỬA LỖI Ở ĐÂY ---
        // Tạo một danh sách chứa các AuditLog sẽ thêm (Thay vì thêm trực tiếp trong vòng lặp)
        var auditEntries = new List<AuditLog>();

        // Lấy danh sách entries ra trước để tránh lỗi "Collection was modified"
        var entries = context.ChangeTracker.Entries().ToList();

        foreach (var entry in entries)
        {
            if (entry.State == EntityState.Detached || entry.State == EntityState.Unchanged) continue;
            if (entry.Entity is AuditLog) continue; // Không audit chính bảng audit

            var audit = new AuditLog
            {
                TableName = entry.Entity.GetType().Name,
                CreatedDate = DateTime.Now,
                UserId = currentUserId,
                Action = entry.State.ToString(),
                IpAddress = _httpContextAccessor.HttpContext?.Connection?.RemoteIpAddress?.ToString()
            };

            var oldValues = new Dictionary<string, object>();
            var newValues = new Dictionary<string, object>();

            foreach (var property in entry.Properties)
            {
                string propertyName = property.Metadata.Name;
                if (property.IsTemporary) continue;

                switch (entry.State)
                {
                    case EntityState.Added:
                        if (property.CurrentValue is not null)
                            newValues[propertyName] = property.CurrentValue;
                        break;
                    case EntityState.Deleted:
                        if (property.OriginalValue is not null)
                            oldValues[propertyName] = property.OriginalValue;
                        break;
                    case EntityState.Modified:
                        if (property.IsModified)
                        {
                            if (property.OriginalValue is not null)
                                oldValues[propertyName] = property.OriginalValue;
                            if (property.CurrentValue is not null)
                                newValues[propertyName] = property.CurrentValue;
                        }
                        break;
                }
            }

            // Chỉ lưu JSON nếu có dữ liệu
            audit.OldValues = oldValues.Count == 0 ? null : JsonSerializer.Serialize(oldValues);
            audit.NewValues = newValues.Count == 0 ? null : JsonSerializer.Serialize(newValues);

            // Thêm vào danh sách tạm
            auditEntries.Add(audit);
        }

        // --- THÊM TẤT CẢ VÀO DB SAU KHI VÒNG LẶP KẾT THÚC ---
        if (auditEntries.Any())
        {
            context.Set<AuditLog>().AddRange(auditEntries);
        }

        return await base.SavingChangesAsync(eventData, result, cancellationToken);
    }
}