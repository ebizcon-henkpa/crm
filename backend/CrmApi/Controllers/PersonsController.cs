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
public class PersonsController : ControllerBase
{
    private readonly CrmDbContext _context;
    private readonly IAuditService _auditService;

    public PersonsController(CrmDbContext context, IAuditService auditService)
    {
        _context = context;
        _auditService = auditService;
    }

    [HttpGet]
    public async Task<ActionResult<List<PersonListDto>>> GetAll(
        [FromQuery] PersonType? type = null,
        [FromQuery] ConsentStatus? consentStatus = null,
        [FromQuery] string? search = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var userId = GetCurrentUserId();
        var query = GetVisiblePersonsQuery(userId);

        if (type.HasValue)
            query = query.Where(p => p.Type == type.Value);

        if (consentStatus.HasValue)
            query = query.Where(p => p.ConsentStatus == consentStatus.Value);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var searchLower = search.ToLower();
            query = query.Where(p =>
                p.FirstName.ToLower().Contains(searchLower) ||
                p.LastName.ToLower().Contains(searchLower) ||
                p.Email.ToLower().Contains(searchLower) ||
                (p.Company != null && p.Company.Name.ToLower().Contains(searchLower)));
        }

        var persons = await query
            .OrderByDescending(p => p.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(p => new PersonListDto(
                p.Id,
                p.Email,
                p.FirstName + " " + p.LastName,
                p.Position,
                p.Type,
                p.Company != null ? p.Company.Name : null,
                p.ConsentStatus,
                p.ConsentStatus == ConsentStatus.Granted,
                p.CreatedAt
            ))
            .ToListAsync();

        return Ok(persons);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<PersonDto>> GetById(Guid id)
    {
        var userId = GetCurrentUserId();
        var person = await GetVisiblePersonsQuery(userId)
            .Include(p => p.Company)
            .Include(p => p.ResponsibleUser)
            .Include(p => p.Tags)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (person == null)
            return NotFound();

        return Ok(MapToDto(person));
    }

    [HttpPost]
    public async Task<ActionResult<PersonDto>> Create([FromBody] CreatePersonDto dto)
    {
        var userId = GetCurrentUserId();

        var person = new Person
        {
            Id = Guid.NewGuid(),
            Email = dto.Email,
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Phone = dto.Phone,
            Mobile = dto.Mobile,
            Position = dto.Position,
            Type = dto.Type,
            CompanyId = dto.CompanyId,
            ResponsibleUserId = dto.ResponsibleUserId ?? userId,
            Notes = dto.Notes,
            LinkedInUrl = dto.LinkedInUrl,
            XingUrl = dto.XingUrl,
            ConsentStatus = ConsentStatus.Pending,
            ConsentRequestedAt = DateTime.UtcNow
        };

        _context.Persons.Add(person);

        if (dto.Tags != null && dto.Tags.Any())
        {
            foreach (var tag in dto.Tags.Distinct())
            {
                _context.PersonTags.Add(new PersonTag
                {
                    Id = Guid.NewGuid(),
                    PersonId = person.Id,
                    Tag = tag
                });
            }
        }

        await _context.SaveChangesAsync();

        await _auditService.LogAsync(userId, AuditAction.Create, "Person", person.Id, newValues: dto);

        var created = await _context.Persons
            .Include(p => p.Company)
            .Include(p => p.ResponsibleUser)
            .Include(p => p.Tags)
            .FirstAsync(p => p.Id == person.Id);

        return CreatedAtAction(nameof(GetById), new { id = person.Id }, MapToDto(created));
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<PersonDto>> Update(Guid id, [FromBody] UpdatePersonDto dto)
    {
        var userId = GetCurrentUserId();
        var person = await GetVisiblePersonsQuery(userId)
            .Include(p => p.Tags)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (person == null)
            return NotFound();

        var oldValues = MapToDto(person);

        if (dto.Email != null) person.Email = dto.Email;
        if (dto.FirstName != null) person.FirstName = dto.FirstName;
        if (dto.LastName != null) person.LastName = dto.LastName;
        if (dto.Phone != null) person.Phone = dto.Phone;
        if (dto.Mobile != null) person.Mobile = dto.Mobile;
        if (dto.Position != null) person.Position = dto.Position;
        if (dto.Type.HasValue) person.Type = dto.Type.Value;
        if (dto.CompanyId.HasValue) person.CompanyId = dto.CompanyId;
        if (dto.ResponsibleUserId.HasValue) person.ResponsibleUserId = dto.ResponsibleUserId.Value;
        if (dto.Notes != null) person.Notes = dto.Notes;
        if (dto.LinkedInUrl != null) person.LinkedInUrl = dto.LinkedInUrl;
        if (dto.XingUrl != null) person.XingUrl = dto.XingUrl;

        person.UpdatedAt = DateTime.UtcNow;

        if (dto.Tags != null)
        {
            _context.PersonTags.RemoveRange(person.Tags);
            foreach (var tag in dto.Tags.Distinct())
            {
                _context.PersonTags.Add(new PersonTag
                {
                    Id = Guid.NewGuid(),
                    PersonId = person.Id,
                    Tag = tag
                });
            }
        }

        await _context.SaveChangesAsync();

        await _auditService.LogAsync(userId, AuditAction.Update, "Person", person.Id, oldValues: oldValues, newValues: dto);

        var updated = await _context.Persons
            .Include(p => p.Company)
            .Include(p => p.ResponsibleUser)
            .Include(p => p.Tags)
            .FirstAsync(p => p.Id == person.Id);

        return Ok(MapToDto(updated));
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(Guid id)
    {
        var userId = GetCurrentUserId();
        var person = await GetVisiblePersonsQuery(userId).FirstOrDefaultAsync(p => p.Id == id);

        if (person == null)
            return NotFound();

        _context.Persons.Remove(person);
        await _context.SaveChangesAsync();

        await _auditService.LogAsync(userId, AuditAction.Delete, "Person", id);

        return NoContent();
    }

    [HttpPut("{id}/consent")]
    public async Task<ActionResult<PersonDto>> UpdateConsent(Guid id, [FromBody] ConsentUpdateDto dto)
    {
        var userId = GetCurrentUserId();
        var person = await GetVisiblePersonsQuery(userId)
            .Include(p => p.Company)
            .Include(p => p.ResponsibleUser)
            .Include(p => p.Tags)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (person == null)
            return NotFound();

        var oldStatus = person.ConsentStatus;
        person.ConsentStatus = dto.Status;
        person.ConsentMethod = dto.Method;

        if (dto.Status == ConsentStatus.Granted)
        {
            person.ConsentGrantedAt = DateTime.UtcNow;
        }

        person.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        var auditAction = dto.Status == ConsentStatus.Granted ? AuditAction.ConsentGranted : AuditAction.ConsentDenied;
        await _auditService.LogAsync(userId, auditAction, "Person", id, 
            oldValues: new { ConsentStatus = oldStatus }, 
            newValues: new { ConsentStatus = dto.Status, dto.Method });

        return Ok(MapToDto(person));
    }

    [HttpGet("{id}/communications")]
    public async Task<ActionResult<List<CommunicationListDto>>> GetCommunications(Guid id)
    {
        var userId = GetCurrentUserId();
        var person = await GetVisiblePersonsQuery(userId).FirstOrDefaultAsync(p => p.Id == id);

        if (person == null)
            return NotFound();

        var communications = await _context.Communications
            .Where(c => c.PersonId == id)
            .OrderByDescending(c => c.CommunicationDate)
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

    private IQueryable<Person> GetVisiblePersonsQuery(Guid userId)
    {
        var user = _context.Users.Find(userId);
        if (user == null)
            return _context.Persons.Where(p => false);

        return user.Visibility switch
        {
            ContactVisibility.All => _context.Persons,
            ContactVisibility.Team when user.TeamId.HasValue => _context.Persons
                .Where(p => p.ResponsibleUser != null && p.ResponsibleUser.TeamId == user.TeamId),
            _ => _context.Persons.Where(p => p.ResponsibleUserId == userId)
        };
    }

    private Guid GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return Guid.Parse(userIdClaim ?? throw new UnauthorizedAccessException());
    }

    private static PersonDto MapToDto(Person person)
    {
        return new PersonDto(
            person.Id,
            person.Email,
            person.FirstName,
            person.LastName,
            person.Phone,
            person.Mobile,
            person.Position,
            person.Type,
            person.CompanyId,
            person.Company?.Name,
            person.ResponsibleUserId,
            person.ResponsibleUser != null ? person.ResponsibleUser.FirstName + " " + person.ResponsibleUser.LastName : null,
            person.ConsentStatus,
            person.ConsentRequestedAt,
            person.ConsentGrantedAt,
            person.ConsentMethod,
            person.CanBeContacted,
            person.Notes,
            person.LinkedInUrl,
            person.XingUrl,
            person.CreatedAt,
            person.UpdatedAt,
            person.Tags.Select(t => t.Tag).ToList()
        );
    }
}
