using BaseTemplate.Application.Common.Interfaces;
using BaseTemplate.Application.Users.Commands.CreateUser;
using BaseTemplate.Domain.Entities;
using BaseTemplate.UnitTests.Application.Auth;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using NSubstitute;

namespace BaseTemplate.UnitTests.Application.Users;

public sealed class CreateUserCommandHandlerTests
{
    private readonly IApplicationDbContext _db = Substitute.For<IApplicationDbContext>();
    private readonly IPasswordHasher _hasher = Substitute.For<IPasswordHasher>();

    private CreateUserCommandHandler CreateHandler() => new(_db, _hasher);

    [Fact]
    public async Task Handle_UniqueEmail_CreatesUserAndReturnsWithoutPassword()
    {
        SetupDb(users: []);
        _hasher.Hash("Senha@123!").Returns("hashed_pw");

        var result = await CreateHandler().Handle(
            new CreateUserCommand("João", "Silva", "joao@test.com", "Senha@123!", null));

        result.IsSuccess.Should().BeTrue();
        result.Value.Email.Should().Be("joao@test.com");
        result.Value.FirstName.Should().Be("João");
        await _db.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_DuplicateEmail_ReturnsConflict()
    {
        var existing = AuthTestHelpers.CreateActiveUser(email: "joao@test.com");
        SetupDb(users: [existing]);

        var result = await CreateHandler().Handle(
            new CreateUserCommand("João", "Outro", "joao@test.com", "Senha@123!", null));

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("USER_EMAIL_ALREADY_EXISTS");
        await _db.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    private void SetupDb(IList<User>? users = null)
    {
        var usersSet = CreateMockDbSet(users ?? []);
        var rolesSet = CreateMockDbSet(new List<Role>());
        var userRolesSet = CreateMockDbSet(new List<UserRole>());
        _db.Users.Returns(usersSet);
        _db.Roles.Returns(rolesSet);
        _db.UserRoles.Returns(userRolesSet);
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
