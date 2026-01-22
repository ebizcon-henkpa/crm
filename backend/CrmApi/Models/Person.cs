namespace CrmApi.Models;

public enum PersonType
{
    Kandidat,
    Ansprechpartner
}

public enum ConsentStatus
{
    Pending,
    Granted,
    Denied,
    Expired
}

public class Person
{
    public Guid Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Mobile { get; set; }
    public string? Position { get; set; }
    public PersonType Type { get; set; }
    
    public Guid? CompanyId { get; set; }
    public Company? Company { get; set; }
    
    public Guid ResponsibleUserId { get; set; }
    public User? ResponsibleUser { get; set; }
    
    public ConsentStatus ConsentStatus { get; set; } = ConsentStatus.Pending;
    public DateTime? ConsentRequestedAt { get; set; }
    public DateTime? ConsentGrantedAt { get; set; }
    public string? ConsentMethod { get; set; }
    
    public string? Notes { get; set; }
    public string? LinkedInUrl { get; set; }
    public string? XingUrl { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    
    public string FullName => $"{FirstName} {LastName}";
    
    public bool CanBeContacted => ConsentStatus == ConsentStatus.Granted;
    
    public ICollection<Communication> Communications { get; set; } = new List<Communication>();
    public ICollection<PersonTag> Tags { get; set; } = new List<PersonTag>();
    public ICollection<JobRequestCandidate> JobRequestCandidates { get; set; } = new List<JobRequestCandidate>();
}

public class PersonTag
{
    public Guid Id { get; set; }
    public Guid PersonId { get; set; }
    public Person? Person { get; set; }
    public string Tag { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
