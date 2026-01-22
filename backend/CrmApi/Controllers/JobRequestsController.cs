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
public class JobRequestsController : ControllerBase
{
    private readonly CrmDbContext _context;
    private readonly IAuditService _auditService;

    public JobRequestsController(CrmDbContext context, IAuditService auditService)
    {
        _context = context;
        _auditService = auditService;
    }

    [HttpGet]
    public async Task<ActionResult<List<JobRequestListDto>>> GetAll(
        [FromQuery] JobRequestStatus? status = null,
        [FromQuery] Guid? companyId = null,
        [FromQuery] string? search = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var query = _context.JobRequests.AsQueryable();

        if (status.HasValue)
            query = query.Where(j => j.Status == status.Value);

        if (companyId.HasValue)
            query = query.Where(j => j.CompanyId == companyId.Value);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var searchLower = search.ToLower();
            query = query.Where(j =>
                j.Title.ToLower().Contains(searchLower) ||
                (j.Location != null && j.Location.ToLower().Contains(searchLower)) ||
                j.Company!.Name.ToLower().Contains(searchLower));
        }

        var jobRequests = await query
            .OrderByDescending(j => j.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(j => new JobRequestListDto(
                j.Id,
                j.Title,
                j.Company != null ? j.Company.Name : null,
                j.Status,
                j.Location,
                j.Deadline,
                j.Candidates.Count,
                j.CreatedAt
            ))
            .ToListAsync();

        return Ok(jobRequests);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<JobRequestDto>> GetById(Guid id)
    {
        var jobRequest = await _context.JobRequests
            .Include(j => j.Company)
            .Include(j => j.ResponsibleUser)
            .Include(j => j.Candidates)
            .FirstOrDefaultAsync(j => j.Id == id);

        if (jobRequest == null)
            return NotFound();

        return Ok(MapToDto(jobRequest));
    }

    [HttpPost]
    public async Task<ActionResult<JobRequestDto>> Create([FromBody] CreateJobRequestDto dto)
    {
        var userId = GetCurrentUserId();

        var jobRequest = new JobRequest
        {
            Id = Guid.NewGuid(),
            Title = dto.Title,
            Description = dto.Description,
            CompanyId = dto.CompanyId,
            ResponsibleUserId = dto.ResponsibleUserId ?? userId,
            Location = dto.Location,
            RemoteAllowed = dto.RemoteAllowed,
            SalaryMin = dto.SalaryMin,
            SalaryMax = dto.SalaryMax,
            Requirements = dto.Requirements,
            Benefits = dto.Benefits,
            StartDate = dto.StartDate,
            Deadline = dto.Deadline,
            PositionsCount = dto.PositionsCount,
            Notes = dto.Notes
        };

        _context.JobRequests.Add(jobRequest);
        await _context.SaveChangesAsync();

        await _auditService.LogAsync(userId, AuditAction.Create, "JobRequest", jobRequest.Id, newValues: dto);

        var created = await _context.JobRequests
            .Include(j => j.Company)
            .Include(j => j.ResponsibleUser)
            .Include(j => j.Candidates)
            .FirstAsync(j => j.Id == jobRequest.Id);

        return CreatedAtAction(nameof(GetById), new { id = jobRequest.Id }, MapToDto(created));
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<JobRequestDto>> Update(Guid id, [FromBody] UpdateJobRequestDto dto)
    {
        var userId = GetCurrentUserId();
        var jobRequest = await _context.JobRequests.FindAsync(id);

        if (jobRequest == null)
            return NotFound();

        if (dto.Title != null) jobRequest.Title = dto.Title;
        if (dto.Description != null) jobRequest.Description = dto.Description;
        if (dto.Status.HasValue) jobRequest.Status = dto.Status.Value;
        if (dto.Location != null) jobRequest.Location = dto.Location;
        if (dto.RemoteAllowed.HasValue) jobRequest.RemoteAllowed = dto.RemoteAllowed.Value;
        if (dto.SalaryMin.HasValue) jobRequest.SalaryMin = dto.SalaryMin;
        if (dto.SalaryMax.HasValue) jobRequest.SalaryMax = dto.SalaryMax;
        if (dto.Requirements != null) jobRequest.Requirements = dto.Requirements;
        if (dto.Benefits != null) jobRequest.Benefits = dto.Benefits;
        if (dto.StartDate.HasValue) jobRequest.StartDate = dto.StartDate;
        if (dto.Deadline.HasValue) jobRequest.Deadline = dto.Deadline;
        if (dto.PositionsCount.HasValue) jobRequest.PositionsCount = dto.PositionsCount;
        if (dto.Notes != null) jobRequest.Notes = dto.Notes;

        jobRequest.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        await _auditService.LogAsync(userId, AuditAction.Update, "JobRequest", jobRequest.Id, newValues: dto);

        var updated = await _context.JobRequests
            .Include(j => j.Company)
            .Include(j => j.ResponsibleUser)
            .Include(j => j.Candidates)
            .FirstAsync(j => j.Id == jobRequest.Id);

        return Ok(MapToDto(updated));
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(Guid id)
    {
        var userId = GetCurrentUserId();
        var jobRequest = await _context.JobRequests.FindAsync(id);

        if (jobRequest == null)
            return NotFound();

        _context.JobRequests.Remove(jobRequest);
        await _context.SaveChangesAsync();

        await _auditService.LogAsync(userId, AuditAction.Delete, "JobRequest", id);

        return NoContent();
    }

    [HttpGet("{id}/candidates")]
    public async Task<ActionResult<List<JobRequestCandidateDto>>> GetCandidates(Guid id)
    {
        var jobRequest = await _context.JobRequests.FindAsync(id);
        if (jobRequest == null)
            return NotFound();

        var candidates = await _context.JobRequestCandidates
            .Where(c => c.JobRequestId == id)
            .Include(c => c.Person)
            .OrderByDescending(c => c.MatchScore)
            .ThenByDescending(c => c.CreatedAt)
            .Select(c => new JobRequestCandidateDto(
                c.Id,
                c.JobRequestId,
                c.PersonId,
                c.Person != null ? c.Person.FirstName + " " + c.Person.LastName : null,
                c.Person != null ? c.Person.Email : null,
                c.Status,
                c.Notes,
                c.MatchScore,
                c.CreatedAt
            ))
            .ToListAsync();

        return Ok(candidates);
    }

    [HttpPost("{id}/candidates")]
    public async Task<ActionResult<JobRequestCandidateDto>> AddCandidate(Guid id, [FromBody] AddCandidateDto dto)
    {
        var userId = GetCurrentUserId();
        var jobRequest = await _context.JobRequests.FindAsync(id);
        if (jobRequest == null)
            return NotFound();

        var person = await _context.Persons.FindAsync(dto.PersonId);
        if (person == null)
            return BadRequest(new { message = "Person nicht gefunden" });

        var existingCandidate = await _context.JobRequestCandidates
            .FirstOrDefaultAsync(c => c.JobRequestId == id && c.PersonId == dto.PersonId);
        if (existingCandidate != null)
            return BadRequest(new { message = "Kandidat bereits hinzugefügt" });

        var candidate = new JobRequestCandidate
        {
            Id = Guid.NewGuid(),
            JobRequestId = id,
            PersonId = dto.PersonId,
            Notes = dto.Notes,
            MatchScore = dto.MatchScore
        };

        _context.JobRequestCandidates.Add(candidate);
        await _context.SaveChangesAsync();

        await _auditService.LogAsync(userId, AuditAction.Create, "JobRequestCandidate", candidate.Id, newValues: dto);

        return Ok(new JobRequestCandidateDto(
            candidate.Id,
            candidate.JobRequestId,
            candidate.PersonId,
            person.FullName,
            person.Email,
            candidate.Status,
            candidate.Notes,
            candidate.MatchScore,
            candidate.CreatedAt
        ));
    }

    [HttpPut("{id}/candidates/{candidateId}")]
    public async Task<ActionResult<JobRequestCandidateDto>> UpdateCandidateStatus(
        Guid id, Guid candidateId, [FromBody] UpdateCandidateStatusDto dto)
    {
        var userId = GetCurrentUserId();
        var candidate = await _context.JobRequestCandidates
            .Include(c => c.Person)
            .FirstOrDefaultAsync(c => c.Id == candidateId && c.JobRequestId == id);

        if (candidate == null)
            return NotFound();

        candidate.Status = dto.Status;
        if (dto.Notes != null) candidate.Notes = dto.Notes;
        candidate.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        await _auditService.LogAsync(userId, AuditAction.Update, "JobRequestCandidate", candidateId, newValues: dto);

        return Ok(new JobRequestCandidateDto(
            candidate.Id,
            candidate.JobRequestId,
            candidate.PersonId,
            candidate.Person?.FullName,
            candidate.Person?.Email,
            candidate.Status,
            candidate.Notes,
            candidate.MatchScore,
            candidate.CreatedAt
        ));
    }

    [HttpDelete("{id}/candidates/{candidateId}")]
    public async Task<ActionResult> RemoveCandidate(Guid id, Guid candidateId)
    {
        var userId = GetCurrentUserId();
        var candidate = await _context.JobRequestCandidates
            .FirstOrDefaultAsync(c => c.Id == candidateId && c.JobRequestId == id);

        if (candidate == null)
            return NotFound();

        _context.JobRequestCandidates.Remove(candidate);
        await _context.SaveChangesAsync();

        await _auditService.LogAsync(userId, AuditAction.Delete, "JobRequestCandidate", candidateId);

        return NoContent();
    }

    private Guid GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return Guid.Parse(userIdClaim ?? throw new UnauthorizedAccessException());
    }

    private static JobRequestDto MapToDto(JobRequest jobRequest)
    {
        return new JobRequestDto(
            jobRequest.Id,
            jobRequest.Title,
            jobRequest.Description,
            jobRequest.CompanyId,
            jobRequest.Company?.Name,
            jobRequest.ResponsibleUserId,
            jobRequest.ResponsibleUser != null ? jobRequest.ResponsibleUser.FirstName + " " + jobRequest.ResponsibleUser.LastName : null,
            jobRequest.Status,
            jobRequest.Location,
            jobRequest.RemoteAllowed,
            jobRequest.SalaryMin,
            jobRequest.SalaryMax,
            jobRequest.Requirements,
            jobRequest.Benefits,
            jobRequest.StartDate,
            jobRequest.Deadline,
            jobRequest.PositionsCount,
            jobRequest.Notes,
            jobRequest.CreatedAt,
            jobRequest.UpdatedAt,
            jobRequest.Candidates.Count
        );
    }
}
