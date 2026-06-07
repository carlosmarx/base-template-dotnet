using BaseTemplate.Application.Auth.Commands.Login;
using BaseTemplate.Application.Common.Interfaces;
using BaseTemplate.Application.Common.Settings;
using BaseTemplate.Domain.Entities;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using NSubstitute;

namespace BaseTemplate.UnitTests.Application.Auth;

public sealed class LoginCommandHandlerTests
{
    private readonly IApplicationDbContext _db = Substitute.For<IApplicationDbContext>();
    private readonly IPasswordHasher _hasher = Substitute.For<IPasswordHasher>();
    private readonly IJwtTokenService _jwt = Substitute.For<IJwtTokenService>();
    private readonly IOptions<SecuritySettings> _settings = Options.Create(new SecuritySettings
    {
        BruteForceMaxAttempts = 5,
        BruteForceLockoutMinutes = 15,
        RefreshTokenExpirationDays = 7,
        AccessTokenExpirationMinutes = 15
    });

    private LoginCommandHandler CreateHandler() => new(_db, _hasher, _jwt, _settings);

    [Fact]
    public async Task Handle_ValidCredentials_ReturnsLoginResponse()
    {
        // Arrange
        var role = AuthTestHelpers.CreateRole("Admin");
        var permission = AuthTestHelpers.CreatePermission("users", "read");
        var user = AuthTestHelpers.CreateActiveUser(
            passwordHash: "hashed_pw",
            rolesWithPermissions: [(role, [permission])]);

        SetupDb(users: [user]);

        _hasher.Verify("correct_password", "hashed_pw").Returns(true);
        _jwt.GenerateAccessToken(user, Arg.Any<IEnumerable<string>>()).Returns("access_token");
        _jwt.GenerateRefreshToken().Returns("raw_refresh");
        _jwt.HashToken("raw_refresh").Returns("hashed_refresh");

        // Act
        var result = await CreateHandler().Handle(new LoginCommand("user@test.com", "correct_password", "127.0.0.1"));

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.AccessToken.Should().Be("access_token");
        result.Value.RefreshToken.Should().Be("raw_refresh");
        result.Value.TokenType.Should().Be("Bearer");
        result.Value.User.Email.Should().Be("user@test.com");
    }

    [Fact]
    public async Task Handle_InvalidPassword_ReturnsAuthInvalidCredentials()
    {
        // Arrange
        var user = AuthTestHelpers.CreateActiveUser(passwordHash: "hashed_pw");
        SetupDb(users: [user]);
        _hasher.Verify("wrong_password", "hashed_pw").Returns(false);

        // Act
        var result = await CreateHandler().Handle(new LoginCommand("user@test.com", "wrong_password", null));

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("AUTH_INVALID_CREDENTIALS");
        await _db.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_UserNotFound_ReturnsAuthInvalidCredentials()
    {
        // Arrange
        SetupDb(users: []);

        // Act
        var result = await CreateHandler().Handle(new LoginCommand("notfound@test.com", "any", null));

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("AUTH_INVALID_CREDENTIALS");
    }

    [Fact]
    public async Task Handle_InactiveUser_ReturnsAccountInactive()
    {
        // Arrange
        var user = AuthTestHelpers.CreateActiveUser(isActive: false);
        SetupDb(users: [user]);

        // Act
        var result = await CreateHandler().Handle(new LoginCommand("user@test.com", "pw", null));

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("AUTH_ACCOUNT_INACTIVE");
    }

    [Fact]
    public async Task Handle_AlreadyLockedAccount_ReturnsLockedError()
    {
        // Arrange
        var user = AuthTestHelpers.CreateActiveUser(passwordHash: "hash");
        for (var i = 0; i < 5; i++)
            user.RecordFailedLogin(5, TimeSpan.FromMinutes(15));

        SetupDb(users: [user]);

        // Act
        var result = await CreateHandler().Handle(new LoginCommand("user@test.com", "any", null));

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("AUTH_ACCOUNT_LOCKED");
    }

    [Fact]
    public async Task Handle_FifthFailedAttempt_LocksAccountAndReturnsLocked()
    {
        // Arrange
        var user = AuthTestHelpers.CreateActiveUser(passwordHash: "hash");
        for (var i = 0; i < 4; i++)
            user.RecordFailedLogin(5, TimeSpan.FromMinutes(15));

        SetupDb(users: [user]);
        _hasher.Verify(Arg.Any<string>(), Arg.Any<string>()).Returns(false);

        // Act
        var result = await CreateHandler().Handle(new LoginCommand("user@test.com", "wrong", null));

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("AUTH_ACCOUNT_LOCKED");
        user.IsLockedOut().Should().BeTrue();
    }

    // ---- Setup helpers ----

    private void SetupDb(IList<User>? users = null, IList<RefreshToken>? tokens = null, IList<AuditLog>? audits = null)
    {
        var usersSet = CreateMockDbSet(users ?? []);
        var tokensSet = CreateMockDbSet(tokens ?? []);
        var auditsSet = CreateMockDbSet(audits ?? []);

        _db.Users.Returns(usersSet);
        _db.RefreshTokens.Returns(tokensSet);
        _db.AuditLogs.Returns(auditsSet);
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
