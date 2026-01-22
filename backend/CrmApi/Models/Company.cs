namespace CrmApi.Models;

public enum CompanyType
{
    Kunde,
    Interessent
}

public class Company
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public CompanyType Type { get; set; } = CompanyType.Interessent;
    
    public string? Street { get; set; }
    public string? City { get; set; }
    public string? PostalCode { get; set; }
    public string? Country { get; set; } = "Deutschland";
    
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Website { get; set; }
    
    public string? Industry { get; set; }
    public int? EmployeeCount { get; set; }
    
    public Guid ResponsibleUserId { get; set; }
    public User? ResponsibleUser { get; set; }
    
    public string? SharePointFolderUrl { get; set; }
    
    public string? Notes { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    
    public ICollection<Person> Contacts { get; set; } = new List<Person>();
    public ICollection<JobRequest> JobRequests { get; set; } = new List<JobRequest>();
    public ICollection<Document> Documents { get; set; } = new List<Document>();
    public ICollection<Communication> Communications { get; set; } = new List<Communication>();
}
