using BaseTemplate.Application.Common.Interfaces;
using BaseTemplate.Application.Users.Commands.UpdateUser;
using BaseTemplate.Domain.Entities;
using BaseTemplate.UnitTests.Application.Auth;
using BaseTemplate.UnitTests.Common;
using FluentAssertions;
using NSubstitute;

namespace BaseTemplate.UnitTests.Application.Users;

public sealed class UpdateUserCommandHandlerTests
{
    private readonly IApplicationDbContext _db = Substitute.For<IApplicationDbContext>();
    private readonly ICacheService _cache = Substitute.For<ICacheService>();
    private UpdateUserCommandHandler CreateHandler() => new(_db, _cache);

    [Fact]
    public async Task Handle_ValidUpdate_UpdatesNameAndInvalidatesCache()
    {
        var user = AuthTestHelpers.CreateActiveUser(email: "user@test.com");
        var dbSet = MockDbSetHelper.CreateMockDbSet<User>([user]);
        _db.Users.Returns(dbSet);

        var result = await CreateHandler().Handle(
            new UpdateUserCommand(user.Id, "João", "Silva", null));

        result.IsSuccess.Should().BeTrue();
        result.Value.FirstName.Should().Be("João");
        result.Value.LastName.Should().Be("Silva");
        await _cache.Received(1).RemoveAsync($"user:{user.Id}", Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_UserNotFound_ReturnsNotFound()
    {
        var dbSet = MockDbSetHelper.CreateMockDbSet<User>([]);
        _db.Users.Returns(dbSet);

        var result = await CreateHandler().Handle(
            new UpdateUserCommand(Guid.NewGuid(), "A", "B", null));

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("USER_NOT_FOUND");
    }

    [Fact]
    public async Task Handle_DuplicateEmail_ReturnsConflict()
    {
        var user1 = AuthTestHelpers.CreateActiveUser(email: "user1@test.com");
        var user2 = AuthTestHelpers.CreateActiveUser(email: "user2@test.com");
        var dbSet = MockDbSetHelper.CreateMockDbSet<User>([user1, user2]);
        _db.Users.Returns(dbSet);

        var result = await CreateHandler().Handle(
            new UpdateUserCommand(user1.Id, "A", "B", "user2@test.com"));

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("USER_EMAIL_ALREADY_EXISTS");
    }
}
