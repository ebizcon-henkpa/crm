using CrmApi.Models;

namespace CrmApi.DTOs;

public record CommunicationDto(
    Guid Id,
    CommunicationType Type,
    CommunicationDirection Direction,
    string Subject,
    string? Body,
    Guid? PersonId,
    string? PersonName,
    Guid? CompanyId,
    string? CompanyName,
    Guid? JobRequestId,
    string? JobRequestTitle,
    Guid CreatedByUserId,
    string? CreatedByUserName,
    string? OutlookMessageId,
    DateTime CommunicationDate,
    DateTime CreatedAt,
    List<AttachmentDto> Attachments
);

public record CreateCommunicationDto(
    CommunicationType Type,
    CommunicationDirection Direction,
    string Subject,
    string? Body,
    Guid? PersonId,
    Guid? CompanyId,
    Guid? JobRequestId,
    DateTime? CommunicationDate
);

public record CommunicationListDto(
    Guid Id,
    CommunicationType Type,
    CommunicationDirection Direction,
    string Subject,
    string? PersonName,
    string? CompanyName,
    string? CreatedByUserName,
    DateTime CommunicationDate
);

public record AttachmentDto(
    Guid Id,
    string FileName,
    string? SharePointUrl,
    long? FileSize,
    string? ContentType
);
