using BaseTemplate.Application.Common.Interfaces;
using BaseTemplate.Application.Permissions.Commands.CreatePermission;
using BaseTemplate.Domain.Entities;
using BaseTemplate.UnitTests.Application.Auth;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using NSubstitute;

namespace BaseTemplate.UnitTests.Application.Permissions;

public sealed class CreatePermissionCommandHandlerTests
{
    private readonly IApplicationDbContext _db = Substitute.For<IApplicationDbContext>();

    private CreatePermissionCommandHandler CreateHandler() => new(_db);

    [Fact]
    public async Task Handle_UniqueCode_CreatesAndReturnsPermission()
    {
        SetupDb(permissions: []);

        var result = await CreateHandler().Handle(new CreatePermissionCommand("reports", "read", "Ler relatórios"));

        result.IsSuccess.Should().BeTrue();
        result.Value.Code.Should().Be("reports.read");
        result.Value.Resource.Should().Be("reports");
        result.Value.Action.Should().Be("read");
        result.Value.IsSystem.Should().BeFalse();
        await _db.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_DuplicateCode_ReturnsConflict()
    {
        var existing = Permission.Create("reports", "read");
        SetupDb(permissions: [existing]);

        var result = await CreateHandler().Handle(new CreatePermissionCommand("reports", "read", null));

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("PERMISSION_CODE_EXISTS");
        await _db.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_ResourceAndActionNormalized_CodeIsLowercase()
    {
        SetupDb(permissions: []);

        var result = await CreateHandler().Handle(new CreatePermissionCommand("Reports", "READ", null));

        result.IsSuccess.Should().BeTrue();
        result.Value.Code.Should().Be("reports.read");
    }

    private void SetupDb(IList<Permission>? permissions = null)
    {
        var permSet = CreateMockDbSet(permissions ?? []);
        _db.Permissions.Returns(permSet);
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
