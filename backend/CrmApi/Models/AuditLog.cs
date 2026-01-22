namespace CrmApi.Models;

public enum AuditAction
{
    Create,
    Update,
    Delete,
    View,
    ConsentRequested,
    ConsentGranted,
    ConsentDenied,
    Login,
    Logout
}

public class AuditLog
{
    public Guid Id { get; set; }
    
    public Guid? UserId { get; set; }
    public User? User { get; set; }
    
    public AuditAction Action { get; set; }
    public string EntityType { get; set; } = string.Empty;
    public Guid? EntityId { get; set; }
    
    public string? OldValues { get; set; }
    public string? NewValues { get; set; }
    
    public string? IpAddress { get; set; }
    public string? UserAgent { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
