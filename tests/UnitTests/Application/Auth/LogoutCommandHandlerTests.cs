using BaseTemplate.Application.Auth.Commands.Logout;
using BaseTemplate.Application.Common.Interfaces;
using BaseTemplate.Domain.Entities;
using BaseTemplate.UnitTests.Common;
using FluentAssertions;
using NSubstitute;

namespace BaseTemplate.UnitTests.Application.Auth;

public sealed class LogoutCommandHandlerTests
{
    private readonly IApplicationDbContext _db = Substitute.For<IApplicationDbContext>();
    private readonly IJwtTokenService _jwt = Substitute.For<IJwtTokenService>();
    private LogoutCommandHandler CreateHandler() => new(_db, _jwt);

    [Fact]
    public async Task Handle_ActiveToken_RevokesToken()
    {
        var userId = Guid.NewGuid();
        var token = AuthTestHelpers.CreateActiveRefreshToken(userId, "hash123");
        _jwt.HashToken("raw_token").Returns("hash123");
        var tokenSet = MockDbSetHelper.CreateMockDbSet<RefreshToken>([token]);
        var auditSet = MockDbSetHelper.CreateMockDbSet<AuditLog>([]);
        _db.RefreshTokens.Returns(tokenSet);
        _db.AuditLogs.Returns(auditSet);

        var result = await CreateHandler().Handle(
            new LogoutCommand("raw_token", userId, "127.0.0.1"));

        result.IsSuccess.Should().BeTrue();
        token.IsRevoked.Should().BeTrue();
        await _db.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_TokenNotFound_SucceedsAnyway()
    {
        var userId = Guid.NewGuid();
        _jwt.HashToken("raw_token").Returns("not_found_hash");
        var tokenSet = MockDbSetHelper.CreateMockDbSet<RefreshToken>([]);
        var auditSet = MockDbSetHelper.CreateMockDbSet<AuditLog>([]);
        _db.RefreshTokens.Returns(tokenSet);
        _db.AuditLogs.Returns(auditSet);

        var result = await CreateHandler().Handle(
            new LogoutCommand("raw_token", userId, "127.0.0.1"));

        result.IsSuccess.Should().BeTrue();
    }
}
