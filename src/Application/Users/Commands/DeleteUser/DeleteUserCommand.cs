using BaseTemplate.Domain.Common;

namespace BaseTemplate.Application.Users.Commands.DeleteUser;

public sealed record DeleteUserCommand(Guid Id, Guid DeletedBy);
