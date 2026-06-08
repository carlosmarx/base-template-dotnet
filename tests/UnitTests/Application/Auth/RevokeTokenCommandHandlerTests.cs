using BaseTemplate.Application.Auth.Commands.Revoke;
using BaseTemplate.Application.Common.Interfaces;
using BaseTemplate.Domain.Entities;
using BaseTemplate.UnitTests.Common;
using FluentAssertions;
using NSubstitute;

namespace BaseTemplate.UnitTests.Application.Auth;

public sealed class RevokeTokenCommandHandlerTests
{
    private readonly IApplicationDbContext _db = Substitute.For<IApplicationDbContext>();
    private readonly IJwtTokenService _jwt = Substitute.For<IJwtTokenService>();
    private RevokeTokenCommandHandler CreateHandler() => new(_db, _jwt);

    [Fact]
    public async Task Handle_OwnerRevokesActiveToken_Succeeds()
    {
        var userId = Guid.NewGuid();
        var token = AuthTestHelpers.CreateActiveRefreshToken(userId, "hash");
        _jwt.HashToken("raw").Returns("hash");
        var dbSet = MockDbSetHelper.CreateMockDbSet<RefreshToken>([token]);
        _db.RefreshTokens.Returns(dbSet);

        var result = await CreateHandler().Handle(new RevokeTokenCommand("raw", userId, "127.0.0.1"));

        result.IsSuccess.Should().BeTrue();
        token.IsRevoked.Should().BeTrue();
    }

    [Fact]
    public async Task Handle_TokenNotFound_ReturnsNotFound()
    {
        _jwt.HashToken("raw").Returns("hash");
        var dbSet = MockDbSetHelper.CreateMockDbSet<RefreshToken>([]);
        _db.RefreshTokens.Returns(dbSet);

        var result = await CreateHandler().Handle(new RevokeTokenCommand("raw", Guid.NewGuid(), "127.0.0.1"));

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("REFRESHTOKEN_NOT_FOUND");
    }

    [Fact]
    public async Task Handle_AlreadyRevoked_ReturnsAlreadyRevoked()
    {
        var userId = Guid.NewGuid();
        var token = AuthTestHelpers.CreateRevokedRefreshToken(userId, "hash");
        _jwt.HashToken("raw").Returns("hash");
        var dbSet = MockDbSetHelper.CreateMockDbSet<RefreshToken>([token]);
        _db.RefreshTokens.Returns(dbSet);

        var result = await CreateHandler().Handle(new RevokeTokenCommand("raw", userId, "127.0.0.1"));

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("AUTH_TOKEN_ALREADY_REVOKED");
    }

    [Fact]
    public async Task Handle_WrongOwner_ReturnsForbidden()
    {
        var ownerId = Guid.NewGuid();
        var requesterId = Guid.NewGuid();
        var token = AuthTestHelpers.CreateActiveRefreshToken(ownerId, "hash");
        _jwt.HashToken("raw").Returns("hash");
        var dbSet = MockDbSetHelper.CreateMockDbSet<RefreshToken>([token]);
        _db.RefreshTokens.Returns(dbSet);

        var result = await CreateHandler().Handle(new RevokeTokenCommand("raw", requesterId, "127.0.0.1"));

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("FORBIDDEN");
    }
}
