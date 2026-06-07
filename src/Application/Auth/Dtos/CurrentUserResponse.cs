namespace BaseTemplate.Application.Auth.Dtos;

public sealed record CurrentUserResponse(
    Guid Id,
    string FirstName,
    string LastName,
    string Email,
    IEnumerable<string> Roles,
    IEnumerable<string> Permissions);
