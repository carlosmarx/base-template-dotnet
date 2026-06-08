using BaseTemplate.Application.Auth.Dtos;
using BaseTemplate.Application.Common.Interfaces;
using BaseTemplate.Application.Common.Settings;
using BaseTemplate.Domain.Common;
using BaseTemplate.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace BaseTemplate.Application.Auth.Commands.Login;

public sealed class LoginCommandHandler
{
    private readonly IApplicationDbContext _db;
    private readonly IPasswordHasher _hasher;
    private readonly IJwtTokenService _jwt;
    private readonly SecuritySettings _security;

    public LoginCommandHandler(
        IApplicationDbContext db,
        IPasswordHasher hasher,
        IJwtTokenService jwt,
        IOptions<SecuritySettings> security)
    {
        _db = db;
        _hasher = hasher;
        _jwt = jwt;
        _security = security.Value;
    }

    public async Task<Result<LoginResponse>> Handle(LoginCommand command, CancellationToken ct = default)
    {
        var user = await _db.Users
            .IgnoreQueryFilters()
            .Include(u => u.UserRoles).ThenInclude(ur => ur.Role).ThenInclude(r => r.RolePermissions).ThenInclude(rp => rp.Permission)
            .FirstOrDefaultAsync(u => u.Email == command.Email.ToLowerInvariant(), ct);

        if (user is null || user.IsDeleted)
        {
            await WriteLoginAuditAsync(null, "FAILURE:USER_NOT_FOUND", command, ct);
            return Result<LoginResponse>.Failure(Error.Unauthorized("AUTH_INVALID_CREDENTIALS", "E-mail ou senha inválidos."));
        }

        if (!user.IsActive)
        {
            await WriteLoginAuditAsync(user.Id, "FAILURE:INACTIVE", command, ct);
            return Result<LoginResponse>.Failure(Error.Unauthorized("AUTH_ACCOUNT_INACTIVE", "Conta desativada."));
        }

        if (user.IsLockedOut())
        {
            await WriteLoginAuditAsync(user.Id, "FAILURE:LOCKED", command, ct);
            return Result<LoginResponse>.Failure(Error.Unauthorized("AUTH_ACCOUNT_LOCKED", "Conta bloqueada temporariamente. Tente novamente mais tarde."));
        }

        if (!_hasher.Verify(command.Password, user.PasswordHash))
        {
            user.RecordFailedLogin(
                _security.BruteForceMaxAttempts,
                TimeSpan.FromMinutes(_security.BruteForceLockoutMinutes));

            await _db.AuditLogs.AddAsync(AuditLog.Create(
                entityName: "Auth",
                action: AuditLog.Actions.Login,
                userId: user.Id,
                newValues: $"{{\"result\":\"FAILURE:INVALID_PASSWORD\",\"email\":\"{command.Email}\"}}",
                ipAddress: command.IpAddress,
                userAgent: command.UserAgent,
                correlationId: command.CorrelationId), ct);

            await _db.SaveChangesAsync(ct);

            if (user.IsLockedOut())
                return Result<LoginResponse>.Failure(Error.Unauthorized("AUTH_ACCOUNT_LOCKED", "Conta bloqueada por excesso de tentativas."));

            return Result<LoginResponse>.Failure(Error.Unauthorized("AUTH_INVALID_CREDENTIALS", "E-mail ou senha inválidos."));
        }

        user.RecordLogin();

        var permissions = user.UserRoles
            .SelectMany(ur => ur.Role.RolePermissions)
            .Select(rp => rp.Permission.Code)
            .Distinct()
            .ToList();

        var accessToken = _jwt.GenerateAccessToken(user, permissions);
        var rawRefreshToken = _jwt.GenerateRefreshToken();
        var tokenHash = _jwt.HashToken(rawRefreshToken);

        var refreshToken = RefreshToken.Create(
            user.Id,
            tokenHash,
            DateTime.UtcNow.AddDays(_security.RefreshTokenExpirationDays),
            command.IpAddress);

        await _db.RefreshTokens.AddAsync(refreshToken, ct);

        await _db.AuditLogs.AddAsync(AuditLog.Create(
            entityName: "Auth",
            action: AuditLog.Actions.Login,
            userId: user.Id,
            newValues: "{\"result\":\"SUCCESS\"}",
            ipAddress: command.IpAddress,
            userAgent: command.UserAgent,
            correlationId: command.CorrelationId), ct);

        await _db.SaveChangesAsync(ct);

        var roles = user.UserRoles.Select(ur => ur.Role.Name).ToList();

        return Result<LoginResponse>.Success(new LoginResponse(
            AccessToken: accessToken,
            RefreshToken: rawRefreshToken,
            TokenType: "Bearer",
            ExpiresIn: _security.AccessTokenExpirationMinutes * 60,
            User: new AuthUserInfo(user.Id, user.FirstName, user.LastName, user.Email, roles)));
    }

    private async Task WriteLoginAuditAsync(Guid? userId, string result, LoginCommand command, CancellationToken ct)
    {
        var entry = AuditLog.Create(
            entityName: "Auth",
            action: AuditLog.Actions.Login,
            userId: userId,
            newValues: $"{{\"result\":\"{result}\",\"email\":\"{command.Email}\"}}",
            ipAddress: command.IpAddress,
            userAgent: command.UserAgent,
            correlationId: command.CorrelationId);

        await _db.AuditLogs.AddAsync(entry, ct);
        await _db.SaveChangesAsync(ct);
    }
}
