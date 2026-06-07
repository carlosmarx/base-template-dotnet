using BaseTemplate.Application.Auth.Dtos;
using BaseTemplate.Domain.Common;

namespace BaseTemplate.Application.Auth.Commands.Refresh;

public sealed record RefreshTokenCommand(string Token, string? IpAddress);
