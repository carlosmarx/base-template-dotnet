using BaseTemplate.Application.Common.Interfaces;
using BaseTemplate.Application.Users.Commands.ResetPassword;
using BaseTemplate.Domain.Entities;
using BaseTemplate.UnitTests.Application.Auth;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using NSubstitute;

namespace BaseTemplate.UnitTests.Application.Users;

public sealed class ResetPasswordCommandHandlerTests
{
    private readonly IApplicationDbContext _db = Substitute.For<IApplicationDbContext>();
    private readonly IPasswordHasher _hasher = Substitute.For<IPasswordHasher>();
    private readonly ICacheService _cache = Substitute.For<ICacheService>();

    private ResetPasswordCommandHandler CreateHandler() => new(_db, _hasher, _cache);

    [Fact]
    public async Task Handle_ValidUser_ChangesPasswordAndRevokesTokens()
    {
        var user = AuthTestHelpers.CreateActiveUser(passwordHash: "old_hash");
        var activeToken = AuthTestHelpers.CreateActiveRefreshToken(user.Id, "token_hash");
        SetRefreshTokens(user, [activeToken]);

        _hasher.Hash("NewSenha@123!").Returns("new_hash");

        var usersSet = CreateMockDbSet(new List<User> { user });
        _db.Users.Returns(usersSet);

        var result = await CreateHandler().Handle(new ResetPasswordCommand(user.Id, "NewSenha@123!"));

        result.IsSuccess.Should().BeTrue();
        user.PasswordHash.Should().Be("new_hash");
        activeToken.IsRevoked.Should().BeTrue("CA001.4: reset de senha deve revogar todos os refresh tokens");
        await _db.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_UserNotFound_ReturnsNotFound()
    {
        var usersSet = CreateMockDbSet(new List<User>());
        _db.Users.Returns(usersSet);

        var result = await CreateHandler().Handle(new ResetPasswordCommand(Guid.NewGuid(), "any"));

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("USER_NOT_FOUND");
    }

    private static void SetRefreshTokens(User user, IList<RefreshToken> tokens)
    {
        var collection = (ICollection<RefreshToken>)typeof(User)
            .GetProperty("RefreshTokens", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance)!
            .GetValue(user)!;
        foreach (var token in tokens) collection.Add(token);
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
