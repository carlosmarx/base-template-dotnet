namespace BaseTemplate.Application.Auth.Commands.Logout;

public sealed record LogoutCommand(string RefreshToken, Guid UserId, string? IpAddress, string? UserAgent = null, string? CorrelationId = null);
