namespace CrmApi.Models;

public enum DocumentType
{
    Vertrag,
    Angebot,
    Rechnung,
    Lebenslauf,
    Zeugnis,
    Sonstiges
}

public class Document
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DocumentType Type { get; set; }
    
    public Guid? CompanyId { get; set; }
    public Company? Company { get; set; }
    
    public Guid? PersonId { get; set; }
    public Person? Person { get; set; }
    
    public string SharePointUrl { get; set; } = string.Empty;
    public string? SharePointItemId { get; set; }
    
    public string? Description { get; set; }
    
    public DateTime? DocumentDate { get; set; }
    public decimal? Amount { get; set; }
    
    public Guid CreatedByUserId { get; set; }
    public User? CreatedByUser { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
