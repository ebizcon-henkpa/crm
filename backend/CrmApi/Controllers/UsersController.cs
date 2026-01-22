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
public class UsersController : ControllerBase
{
    private readonly CrmDbContext _context;
    private readonly IAuthService _authService;
    private readonly IAuditService _auditService;

    public UsersController(CrmDbContext context, IAuthService authService, IAuditService auditService)
    {
        _context = context;
        _authService = authService;
        _auditService = auditService;
    }

    [HttpGet]
    [Authorize(Roles = "Administrator")]
    public async Task<ActionResult<List<UserDto>>> GetAll()
    {
        var users = await _context.Users
            .Include(u => u.Team)
            .OrderBy(u => u.LastName)
            .Select(u => new UserDto(
                u.Id,
                u.Email,
                u.FirstName,
                u.LastName,
                u.Role,
                u.Visibility,
                u.TeamId,
                u.Team != null ? u.Team.Name : null,
                u.IsActive,
                u.CreatedAt
            ))
            .ToListAsync();

        return Ok(users);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<UserDto>> GetById(Guid id)
    {
        var currentUserId = GetCurrentUserId();
        var currentUser = await _context.Users.FindAsync(currentUserId);

        if (currentUser?.Role != UserRole.Administrator && currentUserId != id)
            return Forbid();

        var user = await _context.Users
            .Include(u => u.Team)
            .FirstOrDefaultAsync(u => u.Id == id);

        if (user == null)
            return NotFound();

        return Ok(new UserDto(
            user.Id,
            user.Email,
            user.FirstName,
            user.LastName,
            user.Role,
            user.Visibility,
            user.TeamId,
            user.Team?.Name,
            user.IsActive,
            user.CreatedAt
        ));
    }

    [HttpGet("me")]
    public async Task<ActionResult<UserDto>> GetCurrentUser()
    {
        var userId = GetCurrentUserId();
        var user = await _context.Users
            .Include(u => u.Team)
            .FirstOrDefaultAsync(u => u.Id == userId);

        if (user == null)
            return NotFound();

        return Ok(new UserDto(
            user.Id,
            user.Email,
            user.FirstName,
            user.LastName,
            user.Role,
            user.Visibility,
            user.TeamId,
            user.Team?.Name,
            user.IsActive,
            user.CreatedAt
        ));
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Administrator")]
    public async Task<ActionResult<UserDto>> Update(Guid id, [FromBody] UpdateUserDto dto)
    {
        var user = await _context.Users.FindAsync(id);

        if (user == null)
            return NotFound();

        if (dto.FirstName != null) user.FirstName = dto.FirstName;
        if (dto.LastName != null) user.LastName = dto.LastName;
        if (dto.Role.HasValue) user.Role = dto.Role.Value;
        if (dto.Visibility.HasValue) user.Visibility = dto.Visibility.Value;
        if (dto.TeamId.HasValue) user.TeamId = dto.TeamId;
        if (dto.IsActive.HasValue) user.IsActive = dto.IsActive.Value;

        user.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        var userId = GetCurrentUserId();
        await _auditService.LogAsync(userId, AuditAction.Update, "User", id, newValues: dto);

        var updated = await _context.Users
            .Include(u => u.Team)
            .FirstAsync(u => u.Id == id);

        return Ok(new UserDto(
            updated.Id,
            updated.Email,
            updated.FirstName,
            updated.LastName,
            updated.Role,
            updated.Visibility,
            updated.TeamId,
            updated.Team?.Name,
            updated.IsActive,
            updated.CreatedAt
        ));
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Administrator")]
    public async Task<ActionResult> Delete(Guid id)
    {
        var user = await _context.Users.FindAsync(id);

        if (user == null)
            return NotFound();

        user.IsActive = false;
        user.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        var currentUserId = GetCurrentUserId();
        await _auditService.LogAsync(currentUserId, AuditAction.Delete, "User", id);

        return NoContent();
    }

    [HttpGet("teams")]
    public async Task<ActionResult<List<TeamDto>>> GetTeams()
    {
        var teams = await _context.Teams
            .OrderBy(t => t.Name)
            .Select(t => new TeamDto(
                t.Id,
                t.Name,
                t.Members.Count,
                t.CreatedAt
            ))
            .ToListAsync();

        return Ok(teams);
    }

    [HttpPost("teams")]
    [Authorize(Roles = "Administrator")]
    public async Task<ActionResult<TeamDto>> CreateTeam([FromBody] CreateTeamDto dto)
    {
        var team = new Team
        {
            Id = Guid.NewGuid(),
            Name = dto.Name
        };

        _context.Teams.Add(team);
        await _context.SaveChangesAsync();

        var userId = GetCurrentUserId();
        await _auditService.LogAsync(userId, AuditAction.Create, "Team", team.Id, newValues: dto);

        return CreatedAtAction(nameof(GetTeams), new TeamDto(team.Id, team.Name, 0, team.CreatedAt));
    }

    private Guid GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return Guid.Parse(userIdClaim ?? throw new UnauthorizedAccessException());
    }
}
