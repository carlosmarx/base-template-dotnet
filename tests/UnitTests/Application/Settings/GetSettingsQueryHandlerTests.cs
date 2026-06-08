using BaseTemplate.Application.Common.Interfaces;
using BaseTemplate.Application.Common.Models;
using BaseTemplate.Application.Settings.Queries.GetSettings;
using BaseTemplate.Domain.Entities;
using BaseTemplate.UnitTests.Common;
using FluentAssertions;
using NSubstitute;

namespace BaseTemplate.UnitTests.Application.Settings;

public sealed class GetSettingsQueryHandlerTests
{
    private readonly IApplicationDbContext _db = Substitute.For<IApplicationDbContext>();
    private GetSettingsQueryHandler CreateHandler() => new(_db);

    [Fact]
    public async Task Handle_NoFilter_ReturnsAllSettings()
    {
        var s1 = SystemSetting.Create("app.name", "App", SystemSetting.SettingType.String);
        var s2 = SystemSetting.Create("app.port", "8080", SystemSetting.SettingType.Int);
        var dbSet = MockDbSetHelper.CreateMockDbSet<SystemSetting>([s1, s2]);
        _db.SystemSettings.Returns(dbSet);

        var result = await CreateHandler().Handle(new GetSettingsQuery(new PaginationQuery()));

        result.IsSuccess.Should().BeTrue();
        result.Value.TotalItems.Should().Be(2);
    }

    [Fact]
    public async Task Handle_SearchFilter_ReturnsMatching()
    {
        var s1 = SystemSetting.Create("app.name", "App", SystemSetting.SettingType.String);
        var s2 = SystemSetting.Create("db.host", "localhost", SystemSetting.SettingType.String);
        var dbSet = MockDbSetHelper.CreateMockDbSet<SystemSetting>([s1, s2]);
        _db.SystemSettings.Returns(dbSet);

        var result = await CreateHandler().Handle(
            new GetSettingsQuery(new PaginationQuery { Search = "app" }));

        result.IsSuccess.Should().BeTrue();
        result.Value.TotalItems.Should().Be(1);
        result.Value.Items[0].Key.Should().Be("app.name");
    }

    [Fact]
    public async Task Handle_SecretSettings_AreMasked()
    {
        var secret = SystemSetting.Create("app.secret", "mysecret", SystemSetting.SettingType.String, isSecret: true);
        var dbSet = MockDbSetHelper.CreateMockDbSet<SystemSetting>([secret]);
        _db.SystemSettings.Returns(dbSet);

        var result = await CreateHandler().Handle(new GetSettingsQuery(new PaginationQuery()));

        result.IsSuccess.Should().BeTrue();
        result.Value.Items[0].Value.Should().Be("***");
    }

    [Fact]
    public async Task Handle_SortAsc_ReturnsSortedByKey()
    {
        var s1 = SystemSetting.Create("z.key", "v", SystemSetting.SettingType.String);
        var s2 = SystemSetting.Create("a.key", "v", SystemSetting.SettingType.String);
        var dbSet = MockDbSetHelper.CreateMockDbSet<SystemSetting>([s1, s2]);
        _db.SystemSettings.Returns(dbSet);

        var result = await CreateHandler().Handle(
            new GetSettingsQuery(new PaginationQuery { SortDirection = "asc" }));

        result.IsSuccess.Should().BeTrue();
        result.Value.Items[0].Key.Should().Be("a.key");
    }
}
