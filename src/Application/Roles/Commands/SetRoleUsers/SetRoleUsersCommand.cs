using BaseTemplate.Domain.Common;

namespace BaseTemplate.Application.Roles.Commands.SetRoleUsers;

public sealed record SetRoleUsersCommand(Guid RoleId, IReadOnlyList<Guid> UserIds);
