using BaseTemplate.Application.Common.Interfaces;
using BaseTemplate.Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace BaseTemplate.Application.Auth.Commands.Revoke;

public sealed class RevokeTokenCommandHandler
{
    private readonly IApplicationDbContext _db;
    private readonly IJwtTokenService _jwt;

    public RevokeTokenCommandHandler(IApplicationDbContext db, IJwtTokenService jwt)
    {
        _db = db;
        _jwt = jwt;
    }

    public async Task<Result> Handle(RevokeTokenCommand command, CancellationToken ct = default)
    {
        var tokenHash = _jwt.HashToken(command.RefreshToken);

        var token = await _db.RefreshTokens
            .FirstOrDefaultAsync(rt => rt.TokenHash == tokenHash, ct);

        if (token is null)
            return Result.Failure(Error.NotFound("RefreshToken", tokenHash));

        if (!token.IsActive)
            return Result.Failure(Error.BusinessRule("AUTH_TOKEN_ALREADY_REVOKED", "Token já revogado ou expirado."));

        // Only the owner or an admin may revoke
        if (token.UserId != command.RequestingUserId)
            return Result.Failure(Error.Forbidden());

        token.Revoke(command.IpAddress);
        await _db.SaveChangesAsync(ct);

        return Result.Success();
    }
}
