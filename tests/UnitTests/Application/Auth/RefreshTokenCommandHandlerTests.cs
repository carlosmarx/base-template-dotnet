using BaseTemplate.Application.Auth.Commands.Refresh;
using BaseTemplate.Application.Common.Interfaces;
using BaseTemplate.Application.Common.Settings;
using BaseTemplate.Domain.Entities;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using NSubstitute;

namespace BaseTemplate.UnitTests.Application.Auth;

public sealed class RefreshTokenCommandHandlerTests
{
    private readonly IApplicationDbContext _db = Substitute.For<IApplicationDbContext>();
    private readonly IJwtTokenService _jwt = Substitute.For<IJwtTokenService>();
    private readonly IOptions<SecuritySettings> _settings = Options.Create(new SecuritySettings
    {
        RefreshTokenExpirationDays = 7,
        AccessTokenExpirationMinutes = 15
    });

    private RefreshTokenCommandHandler CreateHandler() => new(_db, _jwt, _settings);

    [Fact]
    public async Task Handle_ValidToken_RotatesTokensAndReturnsNewAccessToken()
    {
        // Arrange
        var role = AuthTestHelpers.CreateRole();
        var user = AuthTestHelpers.CreateActiveUser(rolesWithPermissions: [(role, [])]);
        var existing = AuthTestHelpers.CreateActiveRefreshToken(user.Id, "hashed_token");
        SetTokenUser(existing, user);

        _jwt.HashToken("raw_token").Returns("hashed_token");
        _jwt.GenerateAccessToken(user, Arg.Any<IEnumerable<string>>()).Returns("new_access");
        _jwt.GenerateRefreshToken().Returns("new_raw_refresh");
        _jwt.HashToken("new_raw_refresh").Returns("new_hash");

        SetupDb(tokens: [existing]);

        // Act
        var result = await CreateHandler().Handle(new RefreshTokenCommand("raw_token", "127.0.0.1"));

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.AccessToken.Should().Be("new_access");
        result.Value.RefreshToken.Should().Be("new_raw_refresh");
        existing.IsRevoked.Should().BeTrue("old token must be revoked after rotation");
    }

    [Fact]
    public async Task Handle_RevokedToken_RevokesEntireChainAndReturnsError()
    {
        // Arrange
        var user = AuthTestHelpers.CreateActiveUser();
        var revokedToken = AuthTestHelpers.CreateRevokedRefreshToken(user.Id, "revoked_hash");
        var activeToken = AuthTestHelpers.CreateActiveRefreshToken(user.Id, "active_hash");
        SetTokenUser(revokedToken, user);
        SetTokenUser(activeToken, user);

        _jwt.HashToken("revoked_raw").Returns("revoked_hash");

        SetupDb(tokens: [revokedToken, activeToken]);

        // Act
        var result = await CreateHandler().Handle(new RefreshTokenCommand("revoked_raw", null));

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("AUTH_INVALID_REFRESH_TOKEN");
        activeToken.IsRevoked.Should().BeTrue("chain revocation must revoke all active tokens");
    }

    [Fact]
    public async Task Handle_ExpiredToken_ReturnsExpiredError()
    {
        // Arrange
        var user = AuthTestHelpers.CreateActiveUser();
        var expired = AuthTestHelpers.CreateExpiredRefreshToken(user.Id, "expired_hash");
        SetTokenUser(expired, user);

        _jwt.HashToken("expired_raw").Returns("expired_hash");

        SetupDb(tokens: [expired]);

        // Act
        var result = await CreateHandler().Handle(new RefreshTokenCommand("expired_raw", null));

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("AUTH_REFRESH_TOKEN_EXPIRED");
    }

    [Fact]
    public async Task Handle_TokenNotFound_ReturnsInvalidError()
    {
        // Arrange
        _jwt.HashToken("unknown").Returns("unknown_hash");
        SetupDb(tokens: []);

        // Act
        var result = await CreateHandler().Handle(new RefreshTokenCommand("unknown", null));

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("AUTH_INVALID_REFRESH_TOKEN");
    }

    // ---- Setup helpers ----

    private void SetupDb(IList<RefreshToken>? tokens = null)
    {
        var tokensSet = CreateMockDbSet(tokens ?? []);
        _db.RefreshTokens.Returns(tokensSet);
    }

    private static void SetTokenUser(RefreshToken token, User user)
    {
        typeof(RefreshToken)
            .GetProperty("User", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance)!
            .SetValue(token, user);
    }

    private static DbSet<T> CreateMockDbSet<T>(IList<T> data) where T : class
    {
        var queryable = data.AsQueryable();
        var dbSet = Substitute.For<DbSet<T>, IQueryable<T>, IAsyncEnumerable<T>>();

        ((IQueryable<T>)dbSet).Provider.Returns(new TestAsyncQueryProvider<T>(queryable.Provider));
        ((IQueryable<T>)dbSet).Expression.Returns(queryable.Expression);
        ((IQueryable<T>)dbSet).ElementType.Returns(queryable.ElementType);
        ((IQueryable<T>)dbSet).GetEnumerator().Returns(queryable.GetEnumerator());
        ((IAsyncEnumerable<T>)dbSet).GetAsyncEnumerator(Arg.Any<CancellationToken>())
            .Returns(new TestAsyncEnumerator<T>(queryable.GetEnumerator()));

        return dbSet;
    }
}
