using BaseTemplate.Application.Common.Interfaces;
using BaseTemplate.Application.Roles.Commands.CreateRole;
using BaseTemplate.Domain.Entities;
using BaseTemplate.UnitTests.Application.Auth;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using NSubstitute;

namespace BaseTemplate.UnitTests.Application.Roles;

public sealed class CreateRoleCommandHandlerTests
{
    private readonly IApplicationDbContext _db = Substitute.For<IApplicationDbContext>();

    private CreateRoleCommandHandler CreateHandler() => new(_db);

    [Fact]
    public async Task Handle_UniqueName_CreatesAndReturnsRole()
    {
        SetupDb(roles: []);

        var result = await CreateHandler().Handle(new CreateRoleCommand("Financeiro", "Acesso ao módulo financeiro"));

        result.IsSuccess.Should().BeTrue();
        result.Value.Name.Should().Be("Financeiro");
        result.Value.Description.Should().Be("Acesso ao módulo financeiro");
        result.Value.IsSystem.Should().BeFalse();
        await _db.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_DuplicateName_ReturnsConflict()
    {
        var existing = RolesTestHelpers.CreateRole("Financeiro");
        SetupDb(roles: [existing]);

        var result = await CreateHandler().Handle(new CreateRoleCommand("Financeiro", null));

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("ROLE_NAME_EXISTS");
        await _db.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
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
