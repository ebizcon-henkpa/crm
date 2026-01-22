using CrmApi.Models;

namespace CrmApi.DTOs;

public record UserDto(
    Guid Id,
    string Email,
    string FirstName,
    string LastName,
    UserRole Role,
    ContactVisibility Visibility,
    Guid? TeamId,
    string? TeamName,
    bool IsActive,
    DateTime CreatedAt
);

public record CreateUserDto(
    string Email,
    string FirstName,
    string LastName,
    string Password,
    UserRole Role = UserRole.Berater,
    ContactVisibility Visibility = ContactVisibility.OwnOnly,
    Guid? TeamId = null
);

public record UpdateUserDto(
    string? FirstName,
    string? LastName,
    UserRole? Role,
    ContactVisibility? Visibility,
    Guid? TeamId,
    bool? IsActive
);

public record LoginDto(
    string Email,
    string Password
);

public record LoginResponseDto(
    string Token,
    UserDto User
);

public record TeamDto(
    Guid Id,
    string Name,
    int MemberCount,
    DateTime CreatedAt
);

public record CreateTeamDto(
    string Name
);
