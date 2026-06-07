namespace BaseTemplate.Application.Permissions.Dtos;

public sealed record PermissionResponse(
    Guid Id,
    string Code,
    string Resource,
    string Action,
    string? Description,
    bool IsSystem);
