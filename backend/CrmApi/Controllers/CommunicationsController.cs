using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CrmApi.Data;
using CrmApi.DTOs;
using CrmApi.Models;
using CrmApi.Services;

namespace CrmApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CommunicationsController : ControllerBase
{
    private readonly CrmDbContext _context;
    private readonly IAuditService _auditService;

    public CommunicationsController(CrmDbContext context, IAuditService auditService)
    {
        _context = context;
        _auditService = auditService;
    }

    [HttpGet]
    public async Task<ActionResult<List<CommunicationListDto>>> GetAll(
        [FromQuery] CommunicationType? type = null,
        [FromQuery] Guid? personId = null,
        [FromQuery] Guid? companyId = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var query = _context.Communications.AsQueryable();

        if (type.HasValue)
            query = query.Where(c => c.Type == type.Value);

        if (personId.HasValue)
            query = query.Where(c => c.PersonId == personId.Value);

        if (companyId.HasValue)
            query = query.Where(c => c.CompanyId == companyId.Value);

        var communications = await query
            .OrderByDescending(c => c.CommunicationDate)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(c => new CommunicationListDto(
                c.Id,
                c.Type,
                c.Direction,
                c.Subject,
                c.Person != null ? c.Person.FirstName + " " + c.Person.LastName : null,
                c.Company != null ? c.Company.Name : null,
                c.CreatedByUser != null ? c.CreatedByUser.FirstName + " " + c.CreatedByUser.LastName : null,
                c.CommunicationDate
            ))
            .ToListAsync();

        return Ok(communications);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<CommunicationDto>> GetById(Guid id)
    {
        var communication = await _context.Communications
            .Include(c => c.Person)
            .Include(c => c.Company)
            .Include(c => c.JobRequest)
            .Include(c => c.CreatedByUser)
            .Include(c => c.Attachments)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (communication == null)
            return NotFound();

        return Ok(MapToDto(communication));
    }

    [HttpPost]
    public async Task<ActionResult<CommunicationDto>> Create([FromBody] CreateCommunicationDto dto)
    {
        var userId = GetCurrentUserId();

        var communication = new Communication
        {
            Id = Guid.NewGuid(),
            Type = dto.Type,
            Direction = dto.Direction,
            Subject = dto.Subject,
            Body = dto.Body,
            PersonId = dto.PersonId,
            CompanyId = dto.CompanyId,
            JobRequestId = dto.JobRequestId,
            CreatedByUserId = userId,
            CommunicationDate = dto.CommunicationDate ?? DateTime.UtcNow
        };

        _context.Communications.Add(communication);
        await _context.SaveChangesAsync();

        await _auditService.LogAsync(userId, AuditAction.Create, "Communication", communication.Id, newValues: dto);

        var created = await _context.Communications
            .Include(c => c.Person)
            .Include(c => c.Company)
            .Include(c => c.JobRequest)
            .Include(c => c.CreatedByUser)
            .Include(c => c.Attachments)
            .FirstAsync(c => c.Id == communication.Id);

        return CreatedAtAction(nameof(GetById), new { id = communication.Id }, MapToDto(created));
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(Guid id)
    {
        var userId = GetCurrentUserId();
        var communication = await _context.Communications.FindAsync(id);

        if (communication == null)
            return NotFound();

        _context.Communications.Remove(communication);
        await _context.SaveChangesAsync();

        await _auditService.LogAsync(userId, AuditAction.Delete, "Communication", id);

        return NoContent();
    }

    private Guid GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return Guid.Parse(userIdClaim ?? throw new UnauthorizedAccessException());
    }

    private static CommunicationDto MapToDto(Communication communication)
    {
        return new CommunicationDto(
            communication.Id,
            communication.Type,
            communication.Direction,
            communication.Subject,
            communication.Body,
            communication.PersonId,
            communication.Person != null ? communication.Person.FirstName + " " + communication.Person.LastName : null,
            communication.CompanyId,
            communication.Company?.Name,
            communication.JobRequestId,
            communication.JobRequest?.Title,
            communication.CreatedByUserId,
            communication.CreatedByUser != null ? communication.CreatedByUser.FirstName + " " + communication.CreatedByUser.LastName : null,
            communication.OutlookMessageId,
            communication.CommunicationDate,
            communication.CreatedAt,
            communication.Attachments.Select(a => new AttachmentDto(
                a.Id,
                a.FileName,
                a.SharePointUrl,
                a.FileSize,
                a.ContentType
            )).ToList()
        );
    }
}
