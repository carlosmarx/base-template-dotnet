using BaseTemplate.Application.Auth.Dtos;
using BaseTemplate.Domain.Common;

namespace BaseTemplate.Application.Auth.Commands.Login;

public sealed record LoginCommand(string Email, string Password, string? IpAddress) : ICommand<LoginResponse>;

public interface ICommand<TResult>
{
    // Marker interface for commands that return a result
}
