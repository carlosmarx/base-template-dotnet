using BaseTemplate.Application.Roles.Dtos;
using BaseTemplate.Domain.Common;

namespace BaseTemplate.Application.Roles.Commands.CreateRole;

public sealed record CreateRoleCommand(string Name, string? Description);
