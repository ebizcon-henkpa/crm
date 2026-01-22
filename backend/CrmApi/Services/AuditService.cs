using System.Text.Json;
using CrmApi.Data;
using CrmApi.Models;

namespace CrmApi.Services;

public interface IAuditService
{
    Task LogAsync(Guid? userId, AuditAction action, string entityType, Guid? entityId, 
        object? oldValues = null, object? newValues = null, string? ipAddress = null, string? userAgent = null);
}

public class AuditService : IAuditService
{
    private readonly CrmDbContext _context;

    public AuditService(CrmDbContext context)
    {
        _context = context;
    }

    public async Task LogAsync(Guid? userId, AuditAction action, string entityType, Guid? entityId,
        object? oldValues = null, object? newValues = null, string? ipAddress = null, string? userAgent = null)
    {
        var auditLog = new AuditLog
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Action = action,
            EntityType = entityType,
            EntityId = entityId,
            OldValues = oldValues != null ? JsonSerializer.Serialize(oldValues) : null,
            NewValues = newValues != null ? JsonSerializer.Serialize(newValues) : null,
            IpAddress = ipAddress,
            UserAgent = userAgent,
            CreatedAt = DateTime.UtcNow
        };

        _context.AuditLogs.Add(auditLog);
        await _context.SaveChangesAsync();
    }
}
