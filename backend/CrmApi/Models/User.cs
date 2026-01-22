namespace CrmApi.Models;

public enum UserRole
{
    Administrator,
    Berater,
    Assistenz
}

public enum ContactVisibility
{
    OwnOnly,
    Team,
    All
}

public class User
{
    public Guid Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public UserRole Role { get; set; } = UserRole.Berater;
    public ContactVisibility Visibility { get; set; } = ContactVisibility.OwnOnly;
    public Guid? TeamId { get; set; }
    public Team? Team { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public string FullName => $"{FirstName} {LastName}";

    public ICollection<Person> AssignedPersons { get; set; } = new List<Person>();
    public ICollection<Company> AssignedCompanies { get; set; } = new List<Company>();
    public ICollection<Communication> Communications { get; set; } = new List<Communication>();
}

public class Team
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<User> Members { get; set; } = new List<User>();
}
