using BaseTemplate.Application.Permissions.Dtos;

namespace BaseTemplate.Application.Roles.Dtos;

public sealed record RoleDetailResponse(
    Guid Id,
    string Name,
    string? Description,
    bool IsSystem,
    IReadOnlyList<PermissionResponse> Permissions,
    DateTime CreatedAt);
