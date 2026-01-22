using CrmApi.Models;

namespace CrmApi.DTOs;

public record PersonDto(
    Guid Id,
    string Email,
    string FirstName,
    string LastName,
    string? Phone,
    string? Mobile,
    string? Position,
    PersonType Type,
    Guid? CompanyId,
    string? CompanyName,
    Guid ResponsibleUserId,
    string? ResponsibleUserName,
    ConsentStatus ConsentStatus,
    DateTime? ConsentRequestedAt,
    DateTime? ConsentGrantedAt,
    string? ConsentMethod,
    bool CanBeContacted,
    string? Notes,
    string? LinkedInUrl,
    string? XingUrl,
    DateTime CreatedAt,
    DateTime UpdatedAt,
    List<string> Tags
);

public record CreatePersonDto(
    string Email,
    string FirstName,
    string LastName,
    string? Phone,
    string? Mobile,
    string? Position,
    PersonType Type,
    Guid? CompanyId,
    Guid? ResponsibleUserId,
    string? Notes,
    string? LinkedInUrl,
    string? XingUrl,
    List<string>? Tags
);

public record UpdatePersonDto(
    string? Email,
    string? FirstName,
    string? LastName,
    string? Phone,
    string? Mobile,
    string? Position,
    PersonType? Type,
    Guid? CompanyId,
    Guid? ResponsibleUserId,
    string? Notes,
    string? LinkedInUrl,
    string? XingUrl,
    List<string>? Tags
);

public record PersonListDto(
    Guid Id,
    string Email,
    string FullName,
    string? Position,
    PersonType Type,
    string? CompanyName,
    ConsentStatus ConsentStatus,
    bool CanBeContacted,
    DateTime CreatedAt
);

public record ConsentUpdateDto(
    ConsentStatus Status,
    string? Method
);
