using CrmApi.Models;

namespace CrmApi.DTOs;

public record JobRequestDto(
    Guid Id,
    string Title,
    string? Description,
    Guid CompanyId,
    string? CompanyName,
    Guid ResponsibleUserId,
    string? ResponsibleUserName,
    JobRequestStatus Status,
    string? Location,
    bool RemoteAllowed,
    decimal? SalaryMin,
    decimal? SalaryMax,
    string? Requirements,
    string? Benefits,
    DateTime? StartDate,
    DateTime? Deadline,
    int? PositionsCount,
    string? Notes,
    DateTime CreatedAt,
    DateTime UpdatedAt,
    int CandidateCount
);

public record CreateJobRequestDto(
    string Title,
    string? Description,
    Guid CompanyId,
    Guid? ResponsibleUserId,
    string? Location,
    bool RemoteAllowed = false,
    decimal? SalaryMin = null,
    decimal? SalaryMax = null,
    string? Requirements = null,
    string? Benefits = null,
    DateTime? StartDate = null,
    DateTime? Deadline = null,
    int? PositionsCount = 1,
    string? Notes = null
);

public record UpdateJobRequestDto(
    string? Title,
    string? Description,
    JobRequestStatus? Status,
    string? Location,
    bool? RemoteAllowed,
    decimal? SalaryMin,
    decimal? SalaryMax,
    string? Requirements,
    string? Benefits,
    DateTime? StartDate,
    DateTime? Deadline,
    int? PositionsCount,
    string? Notes
);

public record JobRequestListDto(
    Guid Id,
    string Title,
    string? CompanyName,
    JobRequestStatus Status,
    string? Location,
    DateTime? Deadline,
    int CandidateCount,
    DateTime CreatedAt
);

public record JobRequestCandidateDto(
    Guid Id,
    Guid JobRequestId,
    Guid PersonId,
    string? PersonName,
    string? PersonEmail,
    CandidateStatus Status,
    string? Notes,
    int? MatchScore,
    DateTime CreatedAt
);

public record AddCandidateDto(
    Guid PersonId,
    string? Notes,
    int? MatchScore
);

public record UpdateCandidateStatusDto(
    CandidateStatus Status,
    string? Notes
);
