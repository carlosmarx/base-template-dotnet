using BaseTemplate.Application.Common.Interfaces;
using BaseTemplate.Application.Roles.Commands.UpdateRole;
using BaseTemplate.Domain.Entities;
using BaseTemplate.UnitTests.Application.Auth;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using NSubstitute;

namespace BaseTemplate.UnitTests.Application.Roles;

public sealed class UpdateRoleCommandHandlerTests
{
    private readonly IApplicationDbContext _db = Substitute.For<IApplicationDbContext>();

    private UpdateRoleCommandHandler CreateHandler() => new(_db);

    [Fact]
    public async Task Handle_SystemRoleRename_ReturnsSystemProtectedError()
    {
        var role = RolesTestHelpers.CreateRole("Administrator", isSystem: true);
        SetupDb(roles: [role]);

        var result = await CreateHandler().Handle(new UpdateRoleCommand(role.Id, "Admin Renamed", null));

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("ROLE_SYSTEM_PROTECTED");
    }

    [Fact]
    public async Task Handle_SystemRoleSameName_UpdatesDescriptionSuccessfully()
    {
        var role = RolesTestHelpers.CreateRole("Administrator", isSystem: true);
        SetupDb(roles: [role]);

        var result = await CreateHandler().Handle(new UpdateRoleCommand(role.Id, "Administrator", "Updated description"));

        result.IsSuccess.Should().BeTrue();
        result.Value.Name.Should().Be("Administrator");
        result.Value.Description.Should().Be("Updated description");
    }

    [Fact]
    public async Task Handle_DuplicateName_ReturnsConflict()
    {
        var role1 = RolesTestHelpers.CreateRole("Financeiro");
        var role2 = RolesTestHelpers.CreateRole("Comercial");
        SetupDb(roles: [role1, role2]);

        var result = await CreateHandler().Handle(new UpdateRoleCommand(role2.Id, "Financeiro", null));

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("ROLE_NAME_EXISTS");
    }

    [Fact]
    public async Task Handle_NotFound_ReturnsNotFound()
    {
        SetupDb(roles: []);

        var result = await CreateHandler().Handle(new UpdateRoleCommand(Guid.NewGuid(), "X", null));

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("ROLE_NOT_FOUND");
    }

    [Fact]
    public async Task Handle_ValidUpdate_UpdatesAndReturnsRole()
    {
        var role = RolesTestHelpers.CreateRole("OldName");
        SetupDb(roles: [role]);

        var result = await CreateHandler().Handle(new UpdateRoleCommand(role.Id, "NewName", "New description"));

        result.IsSuccess.Should().BeTrue();
        result.Value.Name.Should().Be("NewName");
        result.Value.Description.Should().Be("New description");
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
