using BaseTemplate.Application.Roles.Dtos;
using BaseTemplate.Domain.Common;

namespace BaseTemplate.Application.Roles.Commands.SetRolePermissions;

public sealed record SetRolePermissionsCommand(Guid RoleId, IReadOnlyList<Guid> PermissionIds);
