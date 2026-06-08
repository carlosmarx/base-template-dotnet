using BaseTemplate.Application.Common.Interfaces;
using BaseTemplate.Application.Common.Models;
using BaseTemplate.Application.Permissions.Queries.GetPermissions;
using BaseTemplate.Domain.Entities;
using BaseTemplate.UnitTests.Common;
using FluentAssertions;
using NSubstitute;

namespace BaseTemplate.UnitTests.Application.Permissions;

public sealed class GetPermissionsQueryHandlerTests
{
    private readonly IApplicationDbContext _db = Substitute.For<IApplicationDbContext>();
    private GetPermissionsQueryHandler CreateHandler() => new(_db);

    [Fact]
    public async Task Handle_NoFilter_ReturnsAll()
    {
        var p1 = CreatePerm("users", "read");
        var p2 = CreatePerm("roles", "create");
        var dbSet = MockDbSetHelper.CreateMockDbSet<Permission>([p1, p2]);
        _db.Permissions.Returns(dbSet);

        var result = await CreateHandler().Handle(new GetPermissionsQuery(new PaginationQuery()));

        result.IsSuccess.Should().BeTrue();
        result.Value.Items.Should().HaveCount(2);
    }

    [Fact]
    public async Task Handle_FilterByResource_ReturnsMatchingOnly()
    {
        var p1 = CreatePerm("users", "read");
        var p2 = CreatePerm("roles", "create");
        var dbSet = MockDbSetHelper.CreateMockDbSet<Permission>([p1, p2]);
        _db.Permissions.Returns(dbSet);

        var result = await CreateHandler().Handle(
            new GetPermissionsQuery(new PaginationQuery(), Resource: "users"));

        result.IsSuccess.Should().BeTrue();
        result.Value.Items.Should().HaveCount(1);
        result.Value.Items[0].Resource.Should().Be("users");
    }

    [Fact]
    public async Task Handle_SearchByCode_ReturnsMatchingOnly()
    {
        var p1 = CreatePerm("users", "read");
        var p2 = CreatePerm("roles", "create");
        var dbSet = MockDbSetHelper.CreateMockDbSet<Permission>([p1, p2]);
        _db.Permissions.Returns(dbSet);

        var result = await CreateHandler().Handle(
            new GetPermissionsQuery(new PaginationQuery { Search = "roles" }));

        result.IsSuccess.Should().BeTrue();
        result.Value.Items.Should().HaveCount(1);
    }

    private static Permission CreatePerm(string resource, string action)
    {
        var p = Permission.Create(resource, action);
        typeof(BaseTemplate.Domain.Abstractions.BaseEntity)
            .GetProperty("Id", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance)!
            .SetValue(p, Guid.NewGuid());
        return p;
    }
}
