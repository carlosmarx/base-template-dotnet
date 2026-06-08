using BaseTemplate.Application.Common.Interfaces;
using BaseTemplate.Application.Users.Dtos;
using BaseTemplate.Application.Users.Queries.GetUserById;
using BaseTemplate.Domain.Entities;
using BaseTemplate.UnitTests.Application.Auth;
using BaseTemplate.UnitTests.Common;
using FluentAssertions;
using NSubstitute;

namespace BaseTemplate.UnitTests.Application.Users;

public sealed class GetUserByIdQueryHandlerTests
{
    private readonly IApplicationDbContext _db = Substitute.For<IApplicationDbContext>();
    private readonly ICacheService _cache = Substitute.For<ICacheService>();
    private GetUserByIdQueryHandler CreateHandler() => new(_db, _cache);

    [Fact]
    public async Task Handle_CacheHit_ReturnsCachedUser()
    {
        var id = Guid.NewGuid();
        var cached = new UserResponse(id, "A", "B", "A B", "a@b.com", true, null, [], DateTime.UtcNow);
        _cache.GetAsync<UserResponse>($"user:{id}", Arg.Any<CancellationToken>()).Returns(cached);

        var result = await CreateHandler().Handle(new GetUserByIdQuery(id));

        result.IsSuccess.Should().BeTrue();
        result.Value.Id.Should().Be(id);
        await _db.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_CacheMiss_UserExists_ReturnsAndCaches()
    {
        var user = AuthTestHelpers.CreateActiveUser(email: "user@test.com");
        _cache.GetAsync<UserResponse>($"user:{user.Id}", Arg.Any<CancellationToken>())
            .Returns((UserResponse?)null);
        var dbSet = MockDbSetHelper.CreateMockDbSet<User>([user]);
        _db.Users.Returns(dbSet);

        var result = await CreateHandler().Handle(new GetUserByIdQuery(user.Id));

        result.IsSuccess.Should().BeTrue();
        result.Value.Email.Should().Be("user@test.com");
        await _cache.Received(1).SetAsync(
            $"user:{user.Id}", Arg.Any<UserResponse>(),
            Arg.Any<TimeSpan?>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_UserNotFound_ReturnsNotFound()
    {
        _cache.GetAsync<UserResponse>(Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns((UserResponse?)null);
        var dbSet = MockDbSetHelper.CreateMockDbSet<User>([]);
        _db.Users.Returns(dbSet);

        var result = await CreateHandler().Handle(new GetUserByIdQuery(Guid.NewGuid()));

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("USER_NOT_FOUND");
    }
}
