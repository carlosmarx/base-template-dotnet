using BaseTemplate.Application.Common.Interfaces;
using BaseTemplate.Application.Common.Models;
using BaseTemplate.Application.Users.Queries.GetUsers;
using BaseTemplate.Domain.Entities;
using BaseTemplate.UnitTests.Application.Auth;
using BaseTemplate.UnitTests.Common;
using FluentAssertions;
using NSubstitute;

namespace BaseTemplate.UnitTests.Application.Users;

public sealed class GetUsersQueryHandlerTests
{
    private readonly IApplicationDbContext _db = Substitute.For<IApplicationDbContext>();
    private GetUsersQueryHandler CreateHandler() => new(_db);

    [Fact]
    public async Task Handle_NoFilter_ReturnsAllUsers()
    {
        var u1 = AuthTestHelpers.CreateActiveUser(email: "a@t.com");
        var u2 = AuthTestHelpers.CreateActiveUser(email: "b@t.com");
        var dbSet = MockDbSetHelper.CreateMockDbSet<User>([u1, u2]);
        _db.Users.Returns(dbSet);

        var result = await CreateHandler().Handle(new GetUsersQuery(new PaginationQuery()));

        result.IsSuccess.Should().BeTrue();
        result.Value.TotalItems.Should().Be(2);
    }

    [Fact]
    public async Task Handle_FilterByIsActive_ReturnsOnlyActive()
    {
        var active = AuthTestHelpers.CreateActiveUser(email: "a@t.com");
        var inactive = AuthTestHelpers.CreateActiveUser(email: "b@t.com", isActive: false);
        var dbSet = MockDbSetHelper.CreateMockDbSet<User>([active, inactive]);
        _db.Users.Returns(dbSet);

        var result = await CreateHandler().Handle(new GetUsersQuery(new PaginationQuery(), IsActive: true));

        result.IsSuccess.Should().BeTrue();
        result.Value.TotalItems.Should().Be(1);
        result.Value.Items[0].IsActive.Should().BeTrue();
    }

    [Fact]
    public async Task Handle_SearchFilter_ReturnsMatchingUsers()
    {
        var u1 = AuthTestHelpers.CreateActiveUser(email: "alice@test.com");
        var u2 = AuthTestHelpers.CreateActiveUser(email: "bob@test.com");
        var dbSet = MockDbSetHelper.CreateMockDbSet<User>([u1, u2]);
        _db.Users.Returns(dbSet);

        var result = await CreateHandler().Handle(
            new GetUsersQuery(new PaginationQuery { Search = "alice" }));

        result.IsSuccess.Should().BeTrue();
        result.Value.TotalItems.Should().Be(1);
    }

    [Fact]
    public async Task Handle_InvalidSortField_ReturnsError()
    {
        var dbSet = MockDbSetHelper.CreateMockDbSet<User>([]);
        _db.Users.Returns(dbSet);

        var result = await CreateHandler().Handle(
            new GetUsersQuery(new PaginationQuery { SortBy = "invalid_field" }));

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("INVALID_SORT_FIELD");
    }

    [Fact]
    public async Task Handle_SortByEmail_ReturnsSorted()
    {
        var u1 = AuthTestHelpers.CreateActiveUser(email: "z@t.com");
        var u2 = AuthTestHelpers.CreateActiveUser(email: "a@t.com");
        var dbSet = MockDbSetHelper.CreateMockDbSet<User>([u1, u2]);
        _db.Users.Returns(dbSet);

        var result = await CreateHandler().Handle(
            new GetUsersQuery(new PaginationQuery { SortBy = "email", SortDirection = "asc" }));

        result.IsSuccess.Should().BeTrue();
        result.Value.Items[0].Email.Should().Be("a@t.com");
    }

    [Fact]
    public async Task Handle_Pagination_RespectsPageSize()
    {
        var users = Enumerable.Range(1, 5).Select(i =>
            AuthTestHelpers.CreateActiveUser(email: $"u{i}@t.com")).ToList();
        var dbSet = MockDbSetHelper.CreateMockDbSet<User>(users);
        _db.Users.Returns(dbSet);

        var result = await CreateHandler().Handle(
            new GetUsersQuery(new PaginationQuery { PageNumber = 1, PageSize = 2 }));

        result.IsSuccess.Should().BeTrue();
        result.Value.Items.Should().HaveCount(2);
        result.Value.TotalItems.Should().Be(5);
    }
}
