using BaseTemplate.Application.Roles.Dtos;
using BaseTemplate.Domain.Common;

namespace BaseTemplate.Application.Roles.Commands.UpdateRole;

public sealed record UpdateRoleCommand(Guid Id, string Name, string? Description);
