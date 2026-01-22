namespace CrmApi.Models;

public enum JobRequestStatus
{
    Open,
    InProgress,
    OnHold,
    Filled,
    Cancelled
}

public class JobRequest
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    
    public Guid CompanyId { get; set; }
    public Company? Company { get; set; }
    
    public Guid ResponsibleUserId { get; set; }
    public User? ResponsibleUser { get; set; }
    
    public JobRequestStatus Status { get; set; } = JobRequestStatus.Open;
    
    public string? Location { get; set; }
    public bool RemoteAllowed { get; set; }
    public decimal? SalaryMin { get; set; }
    public decimal? SalaryMax { get; set; }
    
    public string? Requirements { get; set; }
    public string? Benefits { get; set; }
    
    public DateTime? StartDate { get; set; }
    public DateTime? Deadline { get; set; }
    
    public int? PositionsCount { get; set; } = 1;
    
    public string? Notes { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    
    public ICollection<JobRequestCandidate> Candidates { get; set; } = new List<JobRequestCandidate>();
    public ICollection<Communication> Communications { get; set; } = new List<Communication>();
}

public enum CandidateStatus
{
    Suggested,
    Contacted,
    Interested,
    Interview,
    Offered,
    Hired,
    Rejected,
    Withdrawn
}

public class JobRequestCandidate
{
    public Guid Id { get; set; }
    
    public Guid JobRequestId { get; set; }
    public JobRequest? JobRequest { get; set; }
    
    public Guid PersonId { get; set; }
    public Person? Person { get; set; }
    
    public CandidateStatus Status { get; set; } = CandidateStatus.Suggested;
    
    public string? Notes { get; set; }
    public int? MatchScore { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
