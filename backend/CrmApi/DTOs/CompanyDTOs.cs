using CrmApi.Models;

namespace CrmApi.DTOs;

public record CompanyDto(
    Guid Id,
    string Name,
    CompanyType Type,
    string? Street,
    string? City,
    string? PostalCode,
    string? Country,
    string? Phone,
    string? Email,
    string? Website,
    string? Industry,
    int? EmployeeCount,
    Guid ResponsibleUserId,
    string? ResponsibleUserName,
    string? SharePointFolderUrl,
    string? Notes,
    DateTime CreatedAt,
    DateTime UpdatedAt,
    int ContactCount,
    int OpenJobRequestCount
);

public record CreateCompanyDto(
    string Name,
    CompanyType Type = CompanyType.Interessent,
    string? Street = null,
    string? City = null,
    string? PostalCode = null,
    string? Country = "Deutschland",
    string? Phone = null,
    string? Email = null,
    string? Website = null,
    string? Industry = null,
    int? EmployeeCount = null,
    Guid? ResponsibleUserId = null,
    string? SharePointFolderUrl = null,
    string? Notes = null
);

public record UpdateCompanyDto(
    string? Name,
    CompanyType? Type,
    string? Street,
    string? City,
    string? PostalCode,
    string? Country,
    string? Phone,
    string? Email,
    string? Website,
    string? Industry,
    int? EmployeeCount,
    Guid? ResponsibleUserId,
    string? SharePointFolderUrl,
    string? Notes
);

public record CompanyListDto(
    Guid Id,
    string Name,
    CompanyType Type,
    string? City,
    string? Industry,
    string? ResponsibleUserName,
    int ContactCount,
    int OpenJobRequestCount,
    DateTime CreatedAt
);
