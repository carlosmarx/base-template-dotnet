namespace BaseTemplate.Application.Users.Dtos;

public sealed record UserResponse(
    Guid Id,
    string FirstName,
    string LastName,
    string FullName,
    string Email,
    bool IsActive,
    DateTime? LastLoginAt,
    IReadOnlyList<UserRoleDto> Roles,
    DateTime CreatedAt);

public sealed record UserRoleDto(Guid Id, string Name);
