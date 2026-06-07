using BaseTemplate.Application.Permissions.Dtos;
using BaseTemplate.Domain.Common;

namespace BaseTemplate.Application.Permissions.Commands.CreatePermission;

public sealed record CreatePermissionCommand(string Resource, string Action, string? Description);
