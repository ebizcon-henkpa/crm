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
public class CompaniesController : ControllerBase
{
    private readonly CrmDbContext _context;
    private readonly IAuditService _auditService;

    public CompaniesController(CrmDbContext context, IAuditService auditService)
    {
        _context = context;
        _auditService = auditService;
    }

    [HttpGet]
    public async Task<ActionResult<List<CompanyListDto>>> GetAll(
        [FromQuery] CompanyType? type = null,
        [FromQuery] string? search = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var userId = GetCurrentUserId();
        var query = GetVisibleCompaniesQuery(userId);

        if (type.HasValue)
            query = query.Where(c => c.Type == type.Value);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var searchLower = search.ToLower();
            query = query.Where(c =>
                c.Name.ToLower().Contains(searchLower) ||
                (c.City != null && c.City.ToLower().Contains(searchLower)) ||
                (c.Industry != null && c.Industry.ToLower().Contains(searchLower)));
        }

        var companies = await query
            .OrderByDescending(c => c.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(c => new CompanyListDto(
                c.Id,
                c.Name,
                c.Type,
                c.City,
                c.Industry,
                c.ResponsibleUser != null ? c.ResponsibleUser.FirstName + " " + c.ResponsibleUser.LastName : null,
                c.Contacts.Count,
                c.JobRequests.Count(j => j.Status == JobRequestStatus.Open || j.Status == JobRequestStatus.InProgress),
                c.CreatedAt
            ))
            .ToListAsync();

        return Ok(companies);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<CompanyDto>> GetById(Guid id)
    {
        var userId = GetCurrentUserId();
        var company = await GetVisibleCompaniesQuery(userId)
            .Include(c => c.ResponsibleUser)
            .Include(c => c.Contacts)
            .Include(c => c.JobRequests)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (company == null)
            return NotFound();

        return Ok(MapToDto(company));
    }

    [HttpPost]
    public async Task<ActionResult<CompanyDto>> Create([FromBody] CreateCompanyDto dto)
    {
        var userId = GetCurrentUserId();

        var company = new Company
        {
            Id = Guid.NewGuid(),
            Name = dto.Name,
            Type = dto.Type,
            Street = dto.Street,
            City = dto.City,
            PostalCode = dto.PostalCode,
            Country = dto.Country,
            Phone = dto.Phone,
            Email = dto.Email,
            Website = dto.Website,
            Industry = dto.Industry,
            EmployeeCount = dto.EmployeeCount,
            ResponsibleUserId = dto.ResponsibleUserId ?? userId,
            SharePointFolderUrl = dto.SharePointFolderUrl,
            Notes = dto.Notes
        };

        _context.Companies.Add(company);
        await _context.SaveChangesAsync();

        await _auditService.LogAsync(userId, AuditAction.Create, "Company", company.Id, newValues: dto);

        var created = await _context.Companies
            .Include(c => c.ResponsibleUser)
            .Include(c => c.Contacts)
            .Include(c => c.JobRequests)
            .FirstAsync(c => c.Id == company.Id);

        return CreatedAtAction(nameof(GetById), new { id = company.Id }, MapToDto(created));
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<CompanyDto>> Update(Guid id, [FromBody] UpdateCompanyDto dto)
    {
        var userId = GetCurrentUserId();
        var company = await GetVisibleCompaniesQuery(userId).FirstOrDefaultAsync(c => c.Id == id);

        if (company == null)
            return NotFound();

        if (dto.Name != null) company.Name = dto.Name;
        if (dto.Type.HasValue) company.Type = dto.Type.Value;
        if (dto.Street != null) company.Street = dto.Street;
        if (dto.City != null) company.City = dto.City;
        if (dto.PostalCode != null) company.PostalCode = dto.PostalCode;
        if (dto.Country != null) company.Country = dto.Country;
        if (dto.Phone != null) company.Phone = dto.Phone;
        if (dto.Email != null) company.Email = dto.Email;
        if (dto.Website != null) company.Website = dto.Website;
        if (dto.Industry != null) company.Industry = dto.Industry;
        if (dto.EmployeeCount.HasValue) company.EmployeeCount = dto.EmployeeCount;
        if (dto.ResponsibleUserId.HasValue) company.ResponsibleUserId = dto.ResponsibleUserId.Value;
        if (dto.SharePointFolderUrl != null) company.SharePointFolderUrl = dto.SharePointFolderUrl;
        if (dto.Notes != null) company.Notes = dto.Notes;

        company.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        await _auditService.LogAsync(userId, AuditAction.Update, "Company", company.Id, newValues: dto);

        var updated = await _context.Companies
            .Include(c => c.ResponsibleUser)
            .Include(c => c.Contacts)
            .Include(c => c.JobRequests)
            .FirstAsync(c => c.Id == company.Id);

        return Ok(MapToDto(updated));
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(Guid id)
    {
        var userId = GetCurrentUserId();
        var company = await GetVisibleCompaniesQuery(userId).FirstOrDefaultAsync(c => c.Id == id);

        if (company == null)
            return NotFound();

        _context.Companies.Remove(company);
        await _context.SaveChangesAsync();

        await _auditService.LogAsync(userId, AuditAction.Delete, "Company", id);

        return NoContent();
    }

    [HttpGet("{id}/contacts")]
    public async Task<ActionResult<List<PersonListDto>>> GetContacts(Guid id)
    {
        var userId = GetCurrentUserId();
        var company = await GetVisibleCompaniesQuery(userId).FirstOrDefaultAsync(c => c.Id == id);

        if (company == null)
            return NotFound();

        var contacts = await _context.Persons
            .Where(p => p.CompanyId == id)
            .OrderBy(p => p.LastName)
            .Select(p => new PersonListDto(
                p.Id,
                p.Email,
                p.FirstName + " " + p.LastName,
                p.Position,
                p.Type,
                null,
                p.ConsentStatus,
                p.ConsentStatus == ConsentStatus.Granted,
                p.CreatedAt
            ))
            .ToListAsync();

        return Ok(contacts);
    }

    [HttpGet("{id}/jobrequests")]
    public async Task<ActionResult<List<JobRequestListDto>>> GetJobRequests(Guid id)
    {
        var userId = GetCurrentUserId();
        var company = await GetVisibleCompaniesQuery(userId).FirstOrDefaultAsync(c => c.Id == id);

        if (company == null)
            return NotFound();

        var jobRequests = await _context.JobRequests
            .Where(j => j.CompanyId == id)
            .OrderByDescending(j => j.CreatedAt)
            .Select(j => new JobRequestListDto(
                j.Id,
                j.Title,
                null,
                j.Status,
                j.Location,
                j.Deadline,
                j.Candidates.Count,
                j.CreatedAt
            ))
            .ToListAsync();

        return Ok(jobRequests);
    }

    [HttpGet("{id}/documents")]
    public async Task<ActionResult<List<DocumentListDto>>> GetDocuments(Guid id)
    {
        var userId = GetCurrentUserId();
        var company = await GetVisibleCompaniesQuery(userId).FirstOrDefaultAsync(c => c.Id == id);

        if (company == null)
            return NotFound();

        var documents = await _context.Documents
            .Where(d => d.CompanyId == id)
            .OrderByDescending(d => d.CreatedAt)
            .Select(d => new DocumentListDto(
                d.Id,
                d.Name,
                d.Type,
                null,
                d.Person != null ? d.Person.FirstName + " " + d.Person.LastName : null,
                d.DocumentDate,
                d.Amount,
                d.CreatedAt
            ))
            .ToListAsync();

        return Ok(documents);
    }

    private IQueryable<Company> GetVisibleCompaniesQuery(Guid userId)
    {
        var user = _context.Users.Find(userId);
        if (user == null)
            return _context.Companies.Where(c => false);

        return user.Visibility switch
        {
            ContactVisibility.All => _context.Companies,
            ContactVisibility.Team when user.TeamId.HasValue => _context.Companies
                .Where(c => c.ResponsibleUser != null && c.ResponsibleUser.TeamId == user.TeamId),
            _ => _context.Companies.Where(c => c.ResponsibleUserId == userId)
        };
    }

    private Guid GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return Guid.Parse(userIdClaim ?? throw new UnauthorizedAccessException());
    }

    private static CompanyDto MapToDto(Company company)
    {
        return new CompanyDto(
            company.Id,
            company.Name,
            company.Type,
            company.Street,
            company.City,
            company.PostalCode,
            company.Country,
            company.Phone,
            company.Email,
            company.Website,
            company.Industry,
            company.EmployeeCount,
            company.ResponsibleUserId,
            company.ResponsibleUser != null ? company.ResponsibleUser.FirstName + " " + company.ResponsibleUser.LastName : null,
            company.SharePointFolderUrl,
            company.Notes,
            company.CreatedAt,
            company.UpdatedAt,
            company.Contacts.Count,
            company.JobRequests.Count(j => j.Status == JobRequestStatus.Open || j.Status == JobRequestStatus.InProgress)
        );
    }
}
