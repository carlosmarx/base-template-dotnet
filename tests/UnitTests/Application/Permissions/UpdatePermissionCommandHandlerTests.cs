using BaseTemplate.Application.Common.Interfaces;
using BaseTemplate.Application.Permissions.Commands.UpdatePermission;
using BaseTemplate.Domain.Entities;
using BaseTemplate.UnitTests.Application.Roles;
using BaseTemplate.UnitTests.Common;
using FluentAssertions;
using NSubstitute;

namespace BaseTemplate.UnitTests.Application.Permissions;

public sealed class UpdatePermissionCommandHandlerTests
{
    private readonly IApplicationDbContext _db = Substitute.For<IApplicationDbContext>();
    private UpdatePermissionCommandHandler CreateHandler() => new(_db);

    [Fact]
    public async Task Handle_PermissionExists_UpdatesDescription()
    {
        var perm = RolesTestHelpers.CreatePermission("users", "read");
        var dbSet = MockDbSetHelper.CreateMockDbSet<Permission>([perm]);
        _db.Permissions.Returns(dbSet);

        var result = await CreateHandler().Handle(
            new UpdatePermissionCommand(perm.Id, "New description"));

        result.IsSuccess.Should().BeTrue();
        result.Value.Description.Should().Be("New description");
        await _db.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_PermissionNotFound_ReturnsNotFound()
    {
        var dbSet = MockDbSetHelper.CreateMockDbSet<Permission>([]);
        _db.Permissions.Returns(dbSet);

        var result = await CreateHandler().Handle(
            new UpdatePermissionCommand(Guid.NewGuid(), "desc"));

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().EndWith("_NOT_FOUND");
    }
}
