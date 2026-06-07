using BaseTemplate.Application.Permissions.Dtos;
using BaseTemplate.Domain.Common;

namespace BaseTemplate.Application.Permissions.Commands.UpdatePermission;

public sealed record UpdatePermissionCommand(Guid Id, string? Description);
