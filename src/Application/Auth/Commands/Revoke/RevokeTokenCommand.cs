namespace BaseTemplate.Application.Auth.Commands.Revoke;

public sealed record RevokeTokenCommand(string RefreshToken, Guid RequestingUserId, string? IpAddress);
