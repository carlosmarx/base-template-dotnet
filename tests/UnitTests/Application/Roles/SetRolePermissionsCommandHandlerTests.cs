using BaseTemplate.Application.Common.Interfaces;
using BaseTemplate.Application.Roles.Commands.SetRolePermissions;
using BaseTemplate.Domain.Entities;
using BaseTemplate.UnitTests.Application.Roles;
using BaseTemplate.UnitTests.Common;
using FluentAssertions;
using NSubstitute;

namespace BaseTemplate.UnitTests.Application.Roles;

public sealed class SetRolePermissionsCommandHandlerTests
{
    private readonly IApplicationDbContext _db = Substitute.For<IApplicationDbContext>();
    private SetRolePermissionsCommandHandler CreateHandler() => new(_db);

    [Fact]
    public async Task Handle_RoleNotFound_ReturnsNotFound()
    {
        var rolesSet = MockDbSetHelper.CreateMockDbSet<Role>([]);
        _db.Roles.Returns(rolesSet);

        var result = await CreateHandler().Handle(
            new SetRolePermissionsCommand(Guid.NewGuid(), []));

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().EndWith("_NOT_FOUND");
    }

    [Fact]
    public async Task Handle_PermissionIdNotFound_ReturnsNotFound()
    {
        var role = RolesTestHelpers.CreateRole("Admin");
        var rolesSet = MockDbSetHelper.CreateMockDbSet<Role>([role]);
        _db.Roles.Returns(rolesSet);
        var permsSet = MockDbSetHelper.CreateMockDbSet<Permission>([]);
        _db.Permissions.Returns(permsSet);

        var nonExistentId = Guid.NewGuid();
        var result = await CreateHandler().Handle(
            new SetRolePermissionsCommand(role.Id, [nonExistentId]));

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().EndWith("_NOT_FOUND");
    }

    [Fact]
    public async Task Handle_EmptyPermissions_ClearsAll()
    {
        var perm = RolesTestHelpers.CreatePermission("users", "read");
        var role = RolesTestHelpers.CreateRoleWithPermissions(perm);
        var rolesSet = MockDbSetHelper.CreateMockDbSet<Role>([role]);
        _db.Roles.Returns(rolesSet);
        var permsSet = MockDbSetHelper.CreateMockDbSet<Permission>([perm]);
        _db.Permissions.Returns(permsSet);
        var rpSet = MockDbSetHelper.CreateMockDbSet<RolePermission>([]);
        _db.RolePermissions.Returns(rpSet);

        var result = await CreateHandler().Handle(
            new SetRolePermissionsCommand(role.Id, []));

        result.IsSuccess.Should().BeTrue();
        await _db.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }
}
