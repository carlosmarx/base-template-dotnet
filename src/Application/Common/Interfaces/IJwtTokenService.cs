using BaseTemplate.Domain.Entities;

namespace BaseTemplate.Application.Common.Interfaces;

public interface IJwtTokenService
{
    string GenerateAccessToken(User user, IEnumerable<string> permissions);
    string GenerateRefreshToken();
    string HashToken(string token);
}
