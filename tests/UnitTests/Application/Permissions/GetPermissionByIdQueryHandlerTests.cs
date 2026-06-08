using BaseTemplate.Application.Common.Interfaces;
using BaseTemplate.Application.Permissions.Queries.GetPermissionById;
using BaseTemplate.Domain.Entities;
using BaseTemplate.UnitTests.Application.Roles;
using BaseTemplate.UnitTests.Common;
using FluentAssertions;
using NSubstitute;

namespace BaseTemplate.UnitTests.Application.Permissions;

public sealed class GetPermissionByIdQueryHandlerTests
{
    private readonly IApplicationDbContext _db = Substitute.For<IApplicationDbContext>();
    private GetPermissionByIdQueryHandler CreateHandler() => new(_db);

    [Fact]
    public async Task Handle_PermissionExists_ReturnsPermission()
    {
        var perm = RolesTestHelpers.CreatePermission("users", "read");
        var dbSet = MockDbSetHelper.CreateMockDbSet<Permission>([perm]);
        _db.Permissions.Returns(dbSet);

        var result = await CreateHandler().Handle(new GetPermissionByIdQuery(perm.Id));

        result.IsSuccess.Should().BeTrue();
        result.Value.Resource.Should().Be("users");
        result.Value.Action.Should().Be("read");
    }

    [Fact]
    public async Task Handle_PermissionNotFound_ReturnsNotFound()
    {
        var dbSet = MockDbSetHelper.CreateMockDbSet<Permission>([]);
        _db.Permissions.Returns(dbSet);

        var result = await CreateHandler().Handle(new GetPermissionByIdQuery(Guid.NewGuid()));

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().EndWith("_NOT_FOUND");
    }
}
