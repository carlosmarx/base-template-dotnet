using BaseTemplate.Application.Auth.Dtos;
using BaseTemplate.Application.Common.Interfaces;
using BaseTemplate.Application.Common.Settings;
using BaseTemplate.Domain.Common;
using BaseTemplate.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace BaseTemplate.Application.Auth.Commands.Refresh;

public sealed class RefreshTokenCommandHandler
{
    private readonly IApplicationDbContext _db;
    private readonly IJwtTokenService _jwt;
    private readonly SecuritySettings _security;

    public RefreshTokenCommandHandler(
        IApplicationDbContext db,
        IJwtTokenService jwt,
        IOptions<SecuritySettings> security)
    {
        _db = db;
        _jwt = jwt;
        _security = security.Value;
    }

    public async Task<Result<LoginResponse>> Handle(RefreshTokenCommand command, CancellationToken ct = default)
    {
        var tokenHash = _jwt.HashToken(command.Token);

        var token = await _db.RefreshTokens
            .Include(rt => rt.User)
                .ThenInclude(u => u.UserRoles)
                    .ThenInclude(ur => ur.Role)
                        .ThenInclude(r => r.RolePermissions)
                            .ThenInclude(rp => rp.Permission)
            .FirstOrDefaultAsync(rt => rt.TokenHash == tokenHash, ct);

        if (token is null)
            return Result<LoginResponse>.Failure(Error.Unauthorized("AUTH_INVALID_REFRESH_TOKEN", "Token inválido."));

        // Reuse detection: revoked token found → revoke entire chain
        if (token.IsRevoked)
        {
            await RevokeChainAsync(token, command.IpAddress, ct);
            return Result<LoginResponse>.Failure(Error.Unauthorized("AUTH_INVALID_REFRESH_TOKEN", "Token inválido ou revogado."));
        }

        if (token.IsExpired)
            return Result<LoginResponse>.Failure(Error.Unauthorized("AUTH_REFRESH_TOKEN_EXPIRED", "Token expirado."));

        var user = token.User;
        if (!user.IsActive || user.IsDeleted)
            return Result<LoginResponse>.Failure(Error.Unauthorized("AUTH_ACCOUNT_INACTIVE", "Conta desativada."));

        var permissions = user.UserRoles
            .SelectMany(ur => ur.Role.RolePermissions)
            .Select(rp => rp.Permission.Code)
            .Distinct()
            .ToList();

        var accessToken = _jwt.GenerateAccessToken(user, permissions);
        var rawNewToken = _jwt.GenerateRefreshToken();
        var newTokenHash = _jwt.HashToken(rawNewToken);

        var newRefreshToken = RefreshToken.Create(
            user.Id,
            newTokenHash,
            DateTime.UtcNow.AddDays(_security.RefreshTokenExpirationDays),
            command.IpAddress);

        await _db.RefreshTokens.AddAsync(newRefreshToken, ct);
        await _db.SaveChangesAsync(ct);

        // Revoke old token, pointing to the new one
        token.Revoke(command.IpAddress, newRefreshToken.Id);
        await _db.SaveChangesAsync(ct);

        var roles = user.UserRoles.Select(ur => ur.Role.Name).ToList();

        return Result<LoginResponse>.Success(new LoginResponse(
            AccessToken: accessToken,
            RefreshToken: rawNewToken,
            TokenType: "Bearer",
            ExpiresIn: _security.AccessTokenExpirationMinutes * 60,
            User: new AuthUserInfo(user.Id, user.FirstName, user.LastName, user.Email, roles)));
    }

    private async Task RevokeChainAsync(RefreshToken token, string? ip, CancellationToken ct)
    {
        // Walk the chain from this token forward and revoke all active descendants
        var allTokens = await _db.RefreshTokens
            .Where(rt => rt.UserId == token.UserId)
            .ToListAsync(ct);

        foreach (var t in allTokens.Where(t => t.IsActive))
            t.Revoke(ip);

        await _db.SaveChangesAsync(ct);
    }
}
