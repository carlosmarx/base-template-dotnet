namespace BaseTemplate.Application.Auth.Dtos;

public sealed record LoginResponse(
    string AccessToken,
    string RefreshToken,
    string TokenType,
    int ExpiresIn,
    AuthUserInfo User);

public sealed record AuthUserInfo(
    Guid Id,
    string FirstName,
    string LastName,
    string Email,
    IEnumerable<string> Roles);
