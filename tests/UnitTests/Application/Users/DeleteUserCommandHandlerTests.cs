using BaseTemplate.Application.Common.Interfaces;
using BaseTemplate.Application.Users.Commands.DeleteUser;
using BaseTemplate.Domain.Entities;
using BaseTemplate.UnitTests.Application.Auth;
using BaseTemplate.UnitTests.Application.Roles;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using NSubstitute;

namespace BaseTemplate.UnitTests.Application.Users;

public sealed class DeleteUserCommandHandlerTests
{
    private readonly IApplicationDbContext _db = Substitute.For<IApplicationDbContext>();
    private readonly ICacheService _cache = Substitute.For<ICacheService>();

    private DeleteUserCommandHandler CreateHandler() => new(_db, _cache);

    [Fact]
    public async Task Handle_LastAdmin_ReturnsLastAdminError()
    {
        // Admin user has a system role; no other users hold that role → adminCount == 0 → blocked
        var sysRole = RolesTestHelpers.CreateRole("Administrator", isSystem: true);
        var admin = AuthTestHelpers.CreateActiveUser(rolesWithPermissions: [(sysRole, [])]);

        var usersSet = CreateMockDbSet(new List<User> { admin });
        // UserRoles for other users with the same sysRole → empty (this admin is the last one)
        var userRolesSet = CreateMockDbSet(new List<UserRole>());
        _db.Users.Returns(usersSet);
        _db.UserRoles.Returns(userRolesSet);

        var result = await CreateHandler().Handle(new DeleteUserCommand(admin.Id, Guid.NewGuid()));

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("USER_LAST_ADMIN");
    }

    [Fact]
    public async Task Handle_NotFound_ReturnsNotFound()
    {
        var usersSet = CreateMockDbSet(new List<User>());
        var userRolesSet = CreateMockDbSet(new List<UserRole>());
        _db.Users.Returns(usersSet);
        _db.UserRoles.Returns(userRolesSet);

        var result = await CreateHandler().Handle(new DeleteUserCommand(Guid.NewGuid(), Guid.NewGuid()));

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("USER_NOT_FOUND");
    }

    [Fact]
    public async Task Handle_RegularUser_SoftDeletesSuccessfully()
    {
        var user = AuthTestHelpers.CreateActiveUser(email: "regular@test.com");
        var usersSet = CreateMockDbSet(new List<User> { user });
        var userRolesSet = CreateMockDbSet(new List<UserRole>());
        _db.Users.Returns(usersSet);
        _db.UserRoles.Returns(userRolesSet);

        var result = await CreateHandler().Handle(new DeleteUserCommand(user.Id, Guid.NewGuid()));

        result.IsSuccess.Should().BeTrue();
        user.IsDeleted.Should().BeTrue();
        await _db.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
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
