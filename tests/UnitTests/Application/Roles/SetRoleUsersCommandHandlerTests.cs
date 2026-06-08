using BaseTemplate.Application.Common.Interfaces;
using BaseTemplate.Application.Roles.Commands.SetRoleUsers;
using BaseTemplate.Domain.Entities;
using BaseTemplate.UnitTests.Application.Auth;
using BaseTemplate.UnitTests.Application.Roles;
using BaseTemplate.UnitTests.Common;
using FluentAssertions;
using NSubstitute;

namespace BaseTemplate.UnitTests.Application.Roles;

public sealed class SetRoleUsersCommandHandlerTests
{
    private readonly IApplicationDbContext _db = Substitute.For<IApplicationDbContext>();
    private SetRoleUsersCommandHandler CreateHandler() => new(_db);

    [Fact]
    public async Task Handle_RoleNotFound_ReturnsNotFound()
    {
        var rolesSet = MockDbSetHelper.CreateMockDbSet<Role>([]);
        _db.Roles.Returns(rolesSet);

        var result = await CreateHandler().Handle(
            new SetRoleUsersCommand(Guid.NewGuid(), []));

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().EndWith("_NOT_FOUND");
    }

    [Fact]
    public async Task Handle_UserIdNotFound_ReturnsNotFound()
    {
        var role = RolesTestHelpers.CreateRole("Admin");
        var rolesSet = MockDbSetHelper.CreateMockDbSet<Role>([role]);
        _db.Roles.Returns(rolesSet);
        var usersSet = MockDbSetHelper.CreateMockDbSet<User>([]);
        _db.Users.Returns(usersSet);

        var result = await CreateHandler().Handle(
            new SetRoleUsersCommand(role.Id, [Guid.NewGuid()]));

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().EndWith("_NOT_FOUND");
    }

    [Fact]
    public async Task Handle_EmptyUsers_ClearsAll()
    {
        var user = AuthTestHelpers.CreateActiveUser(email: "u@t.com");
        var role = RolesTestHelpers.CreateRoleWithUsers("Admin", 1);
        var rolesSet = MockDbSetHelper.CreateMockDbSet<Role>([role]);
        _db.Roles.Returns(rolesSet);
        var usersSet = MockDbSetHelper.CreateMockDbSet<User>([user]);
        _db.Users.Returns(usersSet);
        var urSet = MockDbSetHelper.CreateMockDbSet<UserRole>([]);
        _db.UserRoles.Returns(urSet);

        var result = await CreateHandler().Handle(
            new SetRoleUsersCommand(role.Id, []));

        result.IsSuccess.Should().BeTrue();
        await _db.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }
}
