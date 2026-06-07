namespace BaseTemplate.Application.Roles.Dtos;

public sealed record RoleResponse(
    Guid Id,
    string Name,
    string? Description,
    bool IsSystem,
    int PermissionCount,
    int UserCount,
    DateTime CreatedAt);
