using BaseTemplate.Application.Auth.Queries.GetCurrentUser;
using BaseTemplate.Application.Common.Interfaces;
using BaseTemplate.Domain.Entities;
using BaseTemplate.UnitTests.Application.Auth;
using BaseTemplate.UnitTests.Common;
using FluentAssertions;
using NSubstitute;

namespace BaseTemplate.UnitTests.Application.Auth;

public sealed class GetCurrentUserQueryHandlerTests
{
    private readonly IApplicationDbContext _db = Substitute.For<IApplicationDbContext>();
    private readonly ICurrentUser _currentUser = Substitute.For<ICurrentUser>();
    private GetCurrentUserQueryHandler CreateHandler() => new(_db, _currentUser);

    [Fact]
    public async Task Handle_NotAuthenticated_ReturnsUnauthorized()
    {
        _currentUser.IsAuthenticated.Returns(false);
        _currentUser.Id.Returns((Guid?)null);

        var result = await CreateHandler().Handle();

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("AUTH_UNAUTHORIZED");
    }

    [Fact]
    public async Task Handle_AuthenticatedUserExists_ReturnsCurrentUser()
    {
        var user = AuthTestHelpers.CreateActiveUser(email: "me@test.com");
        _currentUser.IsAuthenticated.Returns(true);
        _currentUser.Id.Returns(user.Id);
        _currentUser.Permissions.Returns(["users.read"]);
        var dbSet = MockDbSetHelper.CreateMockDbSet<User>([user]);
        _db.Users.Returns(dbSet);

        var result = await CreateHandler().Handle();

        result.IsSuccess.Should().BeTrue();
        result.Value.Email.Should().Be("me@test.com");
    }

    [Fact]
    public async Task Handle_AuthenticatedButUserNotInDb_ReturnsNotFound()
    {
        _currentUser.IsAuthenticated.Returns(true);
        _currentUser.Id.Returns(Guid.NewGuid());
        var dbSet = MockDbSetHelper.CreateMockDbSet<User>([]);
        _db.Users.Returns(dbSet);

        var result = await CreateHandler().Handle();

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().EndWith("_NOT_FOUND");
    }
}
