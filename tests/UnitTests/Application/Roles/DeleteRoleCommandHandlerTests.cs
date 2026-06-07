using BaseTemplate.Application.Common.Interfaces;
using BaseTemplate.Application.Roles.Commands.DeleteRole;
using BaseTemplate.Domain.Entities;
using BaseTemplate.UnitTests.Application.Auth;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using NSubstitute;

namespace BaseTemplate.UnitTests.Application.Roles;

public sealed class DeleteRoleCommandHandlerTests
{
    private readonly IApplicationDbContext _db = Substitute.For<IApplicationDbContext>();

    private DeleteRoleCommandHandler CreateHandler() => new(_db);

    [Fact]
    public async Task Handle_SystemRole_ReturnsSystemProtectedError()
    {
        var role = RolesTestHelpers.CreateRole("Administrator", isSystem: true);
        SetupDb(roles: [role]);

        var result = await CreateHandler().Handle(new DeleteRoleCommand(role.Id));

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("ROLE_SYSTEM_PROTECTED");
        await _db.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_RoleWithUsers_ReturnsHasUsersError()
    {
        var role = RolesTestHelpers.CreateRoleWithUsers("Operadores", userCount: 2);
        SetupDb(roles: [role]);

        var result = await CreateHandler().Handle(new DeleteRoleCommand(role.Id));

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("ROLE_HAS_USERS");
        await _db.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_RoleNotFound_ReturnsNotFound()
    {
        SetupDb(roles: []);

        var result = await CreateHandler().Handle(new DeleteRoleCommand(Guid.NewGuid()));

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("ROLE_NOT_FOUND");
    }

    [Fact]
    public async Task Handle_ValidRole_DeletesSuccessfully()
    {
        var role = RolesTestHelpers.CreateRole("Temporario");
        SetupDb(roles: [role]);

        var result = await CreateHandler().Handle(new DeleteRoleCommand(role.Id));

        result.IsSuccess.Should().BeTrue();
        _db.Roles.Received(1).Remove(role);
        await _db.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    private void SetupDb(IList<Role>? roles = null)
    {
        var rolesSet = CreateMockDbSet(roles ?? []);
        _db.Roles.Returns(rolesSet);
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
