namespace CrmApi.Models;

public enum CommunicationType
{
    Email,
    Phone,
    Meeting,
    Note
}

public enum CommunicationDirection
{
    Incoming,
    Outgoing
}

public class Communication
{
    public Guid Id { get; set; }
    public CommunicationType Type { get; set; }
    public CommunicationDirection Direction { get; set; }
    
    public string Subject { get; set; } = string.Empty;
    public string? Body { get; set; }
    
    public Guid? PersonId { get; set; }
    public Person? Person { get; set; }
    
    public Guid? CompanyId { get; set; }
    public Company? Company { get; set; }
    
    public Guid? JobRequestId { get; set; }
    public JobRequest? JobRequest { get; set; }
    
    public Guid CreatedByUserId { get; set; }
    public User? CreatedByUser { get; set; }
    
    public string? OutlookMessageId { get; set; }
    public string? OutlookConversationId { get; set; }
    
    public DateTime CommunicationDate { get; set; } = DateTime.UtcNow;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    public ICollection<CommunicationAttachment> Attachments { get; set; } = new List<CommunicationAttachment>();
}

public class CommunicationAttachment
{
    public Guid Id { get; set; }
    public Guid CommunicationId { get; set; }
    public Communication? Communication { get; set; }
    
    public string FileName { get; set; } = string.Empty;
    public string? SharePointUrl { get; set; }
    public long? FileSize { get; set; }
    public string? ContentType { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
