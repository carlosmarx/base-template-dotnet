using BaseTemplate.Application.Common.Interfaces;
using BaseTemplate.Application.Common.Models;
using BaseTemplate.Application.Roles.Queries.GetRoles;
using BaseTemplate.Domain.Entities;
using BaseTemplate.UnitTests.Common;
using FluentAssertions;
using NSubstitute;

namespace BaseTemplate.UnitTests.Application.Roles;

public sealed class GetRolesQueryHandlerTests
{
    private readonly IApplicationDbContext _db = Substitute.For<IApplicationDbContext>();

    private GetRolesQueryHandler CreateHandler() => new(_db);

    private void SetupRoles(params Role[] roles)
    {
        var dbSet = MockDbSetHelper.CreateMockDbSet<Role>(roles);
        _db.Roles.Returns(dbSet);
    }

    [Fact]
    public async Task Handle_NoFilter_ReturnsAllRoles()
    {
        SetupRoles(RolesTestHelpers.CreateRole("Admin"), RolesTestHelpers.CreateRole("Editor"));

        var result = await CreateHandler().Handle(new GetRolesQuery(new PaginationQuery()));

        result.IsSuccess.Should().BeTrue();
        result.Value.Items.Should().HaveCount(2);
    }

    [Fact]
    public async Task Handle_SearchFilter_ReturnsMatchingOnly()
    {
        SetupRoles(RolesTestHelpers.CreateRole("Administrator"), RolesTestHelpers.CreateRole("Editor"));

        var result = await CreateHandler().Handle(new GetRolesQuery(new PaginationQuery { Search = "Admin" }));

        result.IsSuccess.Should().BeTrue();
        result.Value.Items.Should().HaveCount(1);
        result.Value.Items[0].Name.Should().Be("Administrator");
    }

    [Fact]
    public async Task Handle_EmptyRoles_ReturnsEmptyPage()
    {
        SetupRoles();

        var result = await CreateHandler().Handle(new GetRolesQuery(new PaginationQuery()));

        result.IsSuccess.Should().BeTrue();
        result.Value.TotalItems.Should().Be(0);
    }
}
