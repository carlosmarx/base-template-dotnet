using BaseTemplate.Application.Common.Interfaces;
using BaseTemplate.Application.Settings.Dtos;
using BaseTemplate.Application.Settings.Queries.GetSettingByKey;
using BaseTemplate.Domain.Entities;
using BaseTemplate.UnitTests.Common;
using FluentAssertions;
using NSubstitute;

namespace BaseTemplate.UnitTests.Application.Settings;

public sealed class GetSettingByKeyQueryHandlerTests
{
    private readonly IApplicationDbContext _db = Substitute.For<IApplicationDbContext>();
    private readonly ICacheService _cache = Substitute.For<ICacheService>();
    private GetSettingByKeyQueryHandler CreateHandler() => new(_db, _cache);

    [Fact]
    public async Task Handle_CacheHit_ReturnsCached()
    {
        var cached = new SettingResponse(Guid.NewGuid(), "app.name", "MyApp",
            SystemSetting.SettingType.String, false, DateTime.UtcNow, null);
        _cache.GetAsync<SettingResponse>("setting:app.name", Arg.Any<CancellationToken>())
            .Returns(cached);

        var result = await CreateHandler().Handle(new GetSettingByKeyQuery("app.name"));

        result.IsSuccess.Should().BeTrue();
        result.Value.Value.Should().Be("MyApp");
    }

    [Fact]
    public async Task Handle_CacheMiss_SettingExists_ReturnsAndCaches()
    {
        _cache.GetAsync<SettingResponse>(Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns((SettingResponse?)null);
        var setting = SystemSetting.Create("app.name", "MyApp", SystemSetting.SettingType.String);
        var dbSet = MockDbSetHelper.CreateMockDbSet<SystemSetting>([setting]);
        _db.SystemSettings.Returns(dbSet);

        var result = await CreateHandler().Handle(new GetSettingByKeyQuery("app.name"));

        result.IsSuccess.Should().BeTrue();
        await _cache.Received(1).SetAsync(
            "setting:app.name", Arg.Any<SettingResponse>(),
            Arg.Any<TimeSpan?>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_NotFound_ReturnsNotFound()
    {
        _cache.GetAsync<SettingResponse>(Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns((SettingResponse?)null);
        var dbSet = MockDbSetHelper.CreateMockDbSet<SystemSetting>([]);
        _db.SystemSettings.Returns(dbSet);

        var result = await CreateHandler().Handle(new GetSettingByKeyQuery("nonexistent"));

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("SETTING_NOT_FOUND");
    }

    [Fact]
    public async Task Handle_SecretSetting_MasksValue()
    {
        _cache.GetAsync<SettingResponse>(Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns((SettingResponse?)null);
        var setting = SystemSetting.Create("app.key", "secret", SystemSetting.SettingType.String, isSecret: true);
        var dbSet = MockDbSetHelper.CreateMockDbSet<SystemSetting>([setting]);
        _db.SystemSettings.Returns(dbSet);

        var result = await CreateHandler().Handle(new GetSettingByKeyQuery("app.key"));

        result.IsSuccess.Should().BeTrue();
        result.Value.Value.Should().Be("***");
    }
}
