using CrmApi.Models;

namespace CrmApi.DTOs;

public record DocumentDto(
    Guid Id,
    string Name,
    DocumentType Type,
    Guid? CompanyId,
    string? CompanyName,
    Guid? PersonId,
    string? PersonName,
    string SharePointUrl,
    string? SharePointItemId,
    string? Description,
    DateTime? DocumentDate,
    decimal? Amount,
    Guid CreatedByUserId,
    string? CreatedByUserName,
    DateTime CreatedAt
);

public record CreateDocumentDto(
    string Name,
    DocumentType Type,
    Guid? CompanyId,
    Guid? PersonId,
    string SharePointUrl,
    string? SharePointItemId,
    string? Description,
    DateTime? DocumentDate,
    decimal? Amount
);

public record UpdateDocumentDto(
    string? Name,
    DocumentType? Type,
    string? Description,
    DateTime? DocumentDate,
    decimal? Amount
);

public record DocumentListDto(
    Guid Id,
    string Name,
    DocumentType Type,
    string? CompanyName,
    string? PersonName,
    DateTime? DocumentDate,
    decimal? Amount,
    DateTime CreatedAt
);
