using BaseTemplate.Application.Users.Dtos;
using BaseTemplate.Domain.Common;

namespace BaseTemplate.Application.Users.Commands.CreateUser;

public sealed record CreateUserCommand(
    string FirstName,
    string LastName,
    string Email,
    string Password,
    IReadOnlyList<Guid>? RoleIds);
