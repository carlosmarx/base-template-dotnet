using BaseTemplate.Application.Audit.Queries.GetAuditLogs;
using BaseTemplate.Application.Common.Interfaces;
using BaseTemplate.Domain.Entities;
using BaseTemplate.UnitTests.Common;
using FluentAssertions;
using NSubstitute;

namespace BaseTemplate.UnitTests.Application.Audit;

public sealed class GetAuditLogsQueryHandlerTests
{
    private readonly IApplicationDbContext _db = Substitute.For<IApplicationDbContext>();
    private GetAuditLogsQueryHandler CreateHandler() => new(_db);

    [Fact]
    public async Task Handle_NoFilter_ReturnsAllLogs()
    {
        var logs = new List<AuditLog>
        {
            AuditLog.Create("User", AuditLog.Actions.Create, userId: null),
            AuditLog.Create("Auth", AuditLog.Actions.Login, userId: null)
        };
        var dbSet = MockDbSetHelper.CreateMockDbSet<AuditLog>(logs);
        _db.AuditLogs.Returns(dbSet);

        var result = await CreateHandler().Handle(new GetAuditLogsQuery());

        result.IsSuccess.Should().BeTrue();
        result.Value.TotalItems.Should().Be(2);
    }

    [Fact]
    public async Task Handle_FilterByEntityName_ReturnsMatchingOnly()
    {
        var logs = new List<AuditLog>
        {
            AuditLog.Create("User", AuditLog.Actions.Create, userId: null),
            AuditLog.Create("Auth", AuditLog.Actions.Login, userId: null)
        };
        var dbSet = MockDbSetHelper.CreateMockDbSet<AuditLog>(logs);
        _db.AuditLogs.Returns(dbSet);

        var result = await CreateHandler().Handle(new GetAuditLogsQuery(EntityName: "User"));

        result.IsSuccess.Should().BeTrue();
        result.Value.TotalItems.Should().Be(1);
        result.Value.Items[0].EntityName.Should().Be("User");
    }

    [Fact]
    public async Task Handle_FilterByAction_ReturnsMatchingOnly()
    {
        var logs = new List<AuditLog>
        {
            AuditLog.Create("User", AuditLog.Actions.Create, userId: null),
            AuditLog.Create("Auth", AuditLog.Actions.Login, userId: null)
        };
        var dbSet = MockDbSetHelper.CreateMockDbSet<AuditLog>(logs);
        _db.AuditLogs.Returns(dbSet);

        var result = await CreateHandler().Handle(new GetAuditLogsQuery(Action: "LOGIN"));

        result.IsSuccess.Should().BeTrue();
        result.Value.TotalItems.Should().Be(1);
    }

    [Fact]
    public async Task Handle_PageSizeAbove100_LimitedTo100()
    {
        var dbSet = MockDbSetHelper.CreateMockDbSet<AuditLog>([]);
        _db.AuditLogs.Returns(dbSet);

        var result = await CreateHandler().Handle(new GetAuditLogsQuery(PageSize: 999));

        result.IsSuccess.Should().BeTrue();
        result.Value.PageSize.Should().Be(100);
    }
}
