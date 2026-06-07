using BaseTemplate.Application.Users.Dtos;
using BaseTemplate.Domain.Common;

namespace BaseTemplate.Application.Users.Commands.SetUserStatus;

public sealed record SetUserStatusCommand(Guid Id, bool IsActive);
