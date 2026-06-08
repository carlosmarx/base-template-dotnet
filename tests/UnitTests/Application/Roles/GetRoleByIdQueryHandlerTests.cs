using BaseTemplate.Application.Common.Interfaces;
using BaseTemplate.Application.Roles.Queries.GetRoleById;
using BaseTemplate.Domain.Entities;
using BaseTemplate.UnitTests.Application.Roles;
using BaseTemplate.UnitTests.Common;
using FluentAssertions;
using NSubstitute;

namespace BaseTemplate.UnitTests.Application.Roles;

public sealed class GetRoleByIdQueryHandlerTests
{
    private readonly IApplicationDbContext _db = Substitute.For<IApplicationDbContext>();
    private GetRoleByIdQueryHandler CreateHandler() => new(_db);

    [Fact]
    public async Task Handle_RoleExists_ReturnsRoleWithPermissions()
    {
        var perm = RolesTestHelpers.CreatePermission("users", "read");
        var role = RolesTestHelpers.CreateRoleWithPermissions(perm);
        var dbSet = MockDbSetHelper.CreateMockDbSet<Role>([role]);
        _db.Roles.Returns(dbSet);

        var result = await CreateHandler().Handle(new GetRoleByIdQuery(role.Id));

        result.IsSuccess.Should().BeTrue();
        result.Value.Name.Should().Be(role.Name);
        result.Value.Permissions.Should().HaveCount(1);
    }

    [Fact]
    public async Task Handle_RoleNotFound_ReturnsNotFound()
    {
        var dbSet = MockDbSetHelper.CreateMockDbSet<Role>([]);
        _db.Roles.Returns(dbSet);

        var result = await CreateHandler().Handle(new GetRoleByIdQuery(Guid.NewGuid()));

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().EndWith("_NOT_FOUND");
    }

    [Fact]
    public async Task Handle_RoleWithNoPermissions_ReturnsEmptyPermissions()
    {
        var role = RolesTestHelpers.CreateRole("EmptyRole");
        var dbSet = MockDbSetHelper.CreateMockDbSet<Role>([role]);
        _db.Roles.Returns(dbSet);

        var result = await CreateHandler().Handle(new GetRoleByIdQuery(role.Id));

        result.IsSuccess.Should().BeTrue();
        result.Value.Permissions.Should().BeEmpty();
    }
}
