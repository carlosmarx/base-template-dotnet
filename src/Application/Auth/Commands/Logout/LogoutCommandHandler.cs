using BaseTemplate.Application.Common.Interfaces;
using BaseTemplate.Domain.Common;
using BaseTemplate.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BaseTemplate.Application.Auth.Commands.Logout;

public sealed class LogoutCommandHandler
{
    private readonly IApplicationDbContext _db;
    private readonly IJwtTokenService _jwt;

    public LogoutCommandHandler(IApplicationDbContext db, IJwtTokenService jwt)
    {
        _db = db;
        _jwt = jwt;
    }

    public async Task<Result> Handle(LogoutCommand command, CancellationToken ct = default)
    {
        var tokenHash = _jwt.HashToken(command.RefreshToken);

        var token = await _db.RefreshTokens
            .FirstOrDefaultAsync(rt => rt.TokenHash == tokenHash && rt.UserId == command.UserId, ct);

        if (token is not null && token.IsActive)
            token.Revoke(command.IpAddress);

        var auditLog = AuditLog.Create(
            entityName: "Auth",
            action: AuditLog.Actions.Logout,
            userId: command.UserId,
            ipAddress: command.IpAddress,
            userAgent: command.UserAgent,
            correlationId: command.CorrelationId);

        await _db.AuditLogs.AddAsync(auditLog, ct);
        await _db.SaveChangesAsync(ct);

        return Result.Success();
    }
}
