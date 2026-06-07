using BaseTemplate.Application.Users.Dtos;
using BaseTemplate.Domain.Common;

namespace BaseTemplate.Application.Users.Commands.UpdateUser;

public sealed record UpdateUserCommand(Guid Id, string FirstName, string LastName, string? Email);
