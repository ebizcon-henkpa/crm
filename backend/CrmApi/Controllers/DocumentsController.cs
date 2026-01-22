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
public class DocumentsController : ControllerBase
{
    private readonly CrmDbContext _context;
    private readonly IAuditService _auditService;

    public DocumentsController(CrmDbContext context, IAuditService auditService)
    {
        _context = context;
        _auditService = auditService;
    }

    [HttpGet]
    public async Task<ActionResult<List<DocumentListDto>>> GetAll(
        [FromQuery] DocumentType? type = null,
        [FromQuery] Guid? companyId = null,
        [FromQuery] Guid? personId = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var query = _context.Documents.AsQueryable();

        if (type.HasValue)
            query = query.Where(d => d.Type == type.Value);

        if (companyId.HasValue)
            query = query.Where(d => d.CompanyId == companyId.Value);

        if (personId.HasValue)
            query = query.Where(d => d.PersonId == personId.Value);

        var documents = await query
            .OrderByDescending(d => d.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(d => new DocumentListDto(
                d.Id,
                d.Name,
                d.Type,
                d.Company != null ? d.Company.Name : null,
                d.Person != null ? d.Person.FirstName + " " + d.Person.LastName : null,
                d.DocumentDate,
                d.Amount,
                d.CreatedAt
            ))
            .ToListAsync();

        return Ok(documents);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<DocumentDto>> GetById(Guid id)
    {
        var document = await _context.Documents
            .Include(d => d.Company)
            .Include(d => d.Person)
            .Include(d => d.CreatedByUser)
            .FirstOrDefaultAsync(d => d.Id == id);

        if (document == null)
            return NotFound();

        return Ok(MapToDto(document));
    }

    [HttpPost]
    public async Task<ActionResult<DocumentDto>> Create([FromBody] CreateDocumentDto dto)
    {
        var userId = GetCurrentUserId();

        var document = new Document
        {
            Id = Guid.NewGuid(),
            Name = dto.Name,
            Type = dto.Type,
            CompanyId = dto.CompanyId,
            PersonId = dto.PersonId,
            SharePointUrl = dto.SharePointUrl,
            SharePointItemId = dto.SharePointItemId,
            Description = dto.Description,
            DocumentDate = dto.DocumentDate,
            Amount = dto.Amount,
            CreatedByUserId = userId
        };

        _context.Documents.Add(document);
        await _context.SaveChangesAsync();

        await _auditService.LogAsync(userId, AuditAction.Create, "Document", document.Id, newValues: dto);

        var created = await _context.Documents
            .Include(d => d.Company)
            .Include(d => d.Person)
            .Include(d => d.CreatedByUser)
            .FirstAsync(d => d.Id == document.Id);

        return CreatedAtAction(nameof(GetById), new { id = document.Id }, MapToDto(created));
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<DocumentDto>> Update(Guid id, [FromBody] UpdateDocumentDto dto)
    {
        var userId = GetCurrentUserId();
        var document = await _context.Documents.FindAsync(id);

        if (document == null)
            return NotFound();

        if (dto.Name != null) document.Name = dto.Name;
        if (dto.Type.HasValue) document.Type = dto.Type.Value;
        if (dto.Description != null) document.Description = dto.Description;
        if (dto.DocumentDate.HasValue) document.DocumentDate = dto.DocumentDate;
        if (dto.Amount.HasValue) document.Amount = dto.Amount;

        document.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        await _auditService.LogAsync(userId, AuditAction.Update, "Document", document.Id, newValues: dto);

        var updated = await _context.Documents
            .Include(d => d.Company)
            .Include(d => d.Person)
            .Include(d => d.CreatedByUser)
            .FirstAsync(d => d.Id == document.Id);

        return Ok(MapToDto(updated));
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(Guid id)
    {
        var userId = GetCurrentUserId();
        var document = await _context.Documents.FindAsync(id);

        if (document == null)
            return NotFound();

        _context.Documents.Remove(document);
        await _context.SaveChangesAsync();

        await _auditService.LogAsync(userId, AuditAction.Delete, "Document", id);

        return NoContent();
    }

    private Guid GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return Guid.Parse(userIdClaim ?? throw new UnauthorizedAccessException());
    }

    private static DocumentDto MapToDto(Document document)
    {
        return new DocumentDto(
            document.Id,
            document.Name,
            document.Type,
            document.CompanyId,
            document.Company?.Name,
            document.PersonId,
            document.Person != null ? document.Person.FirstName + " " + document.Person.LastName : null,
            document.SharePointUrl,
            document.SharePointItemId,
            document.Description,
            document.DocumentDate,
            document.Amount,
            document.CreatedByUserId,
            document.CreatedByUser != null ? document.CreatedByUser.FirstName + " " + document.CreatedByUser.LastName : null,
            document.CreatedAt
        );
    }
}
