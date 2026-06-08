using BaseTemplate.Application.Common.Interfaces;
using BaseTemplate.Application.Users.Commands.SetUserStatus;
using BaseTemplate.Domain.Entities;
using BaseTemplate.UnitTests.Application.Auth;
using BaseTemplate.UnitTests.Common;
using FluentAssertions;
using NSubstitute;

namespace BaseTemplate.UnitTests.Application.Users;

public sealed class SetUserStatusCommandHandlerTests
{
    private readonly IApplicationDbContext _db = Substitute.For<IApplicationDbContext>();
    private readonly ICacheService _cache = Substitute.For<ICacheService>();
    private SetUserStatusCommandHandler CreateHandler() => new(_db, _cache);

    [Fact]
    public async Task Handle_DeactivateUser_SetsInactive()
    {
        var user = AuthTestHelpers.CreateActiveUser(email: "user@test.com");
        var dbSet = MockDbSetHelper.CreateMockDbSet<User>([user]);
        _db.Users.Returns(dbSet);

        var result = await CreateHandler().Handle(new SetUserStatusCommand(user.Id, false));

        result.IsSuccess.Should().BeTrue();
        result.Value.IsActive.Should().BeFalse();
        await _cache.Received(1).RemoveAsync($"user:{user.Id}", Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_ActivateUser_SetsActive()
    {
        var user = AuthTestHelpers.CreateActiveUser(email: "user@test.com", isActive: false);
        var dbSet = MockDbSetHelper.CreateMockDbSet<User>([user]);
        _db.Users.Returns(dbSet);

        var result = await CreateHandler().Handle(new SetUserStatusCommand(user.Id, true));

        result.IsSuccess.Should().BeTrue();
        result.Value.IsActive.Should().BeTrue();
    }

    [Fact]
    public async Task Handle_UserNotFound_ReturnsNotFound()
    {
        var dbSet = MockDbSetHelper.CreateMockDbSet<User>([]);
        _db.Users.Returns(dbSet);

        var result = await CreateHandler().Handle(new SetUserStatusCommand(Guid.NewGuid(), false));

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("USER_NOT_FOUND");
    }
}
