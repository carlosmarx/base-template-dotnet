using BaseTemplate.Application.Common.Interfaces;
using BaseTemplate.Application.Settings.Commands.DeleteSetting;
using BaseTemplate.Domain.Entities;
using BaseTemplate.UnitTests.Common;
using FluentAssertions;
using NSubstitute;

namespace BaseTemplate.UnitTests.Application.Settings;

public sealed class DeleteSettingCommandHandlerTests
{
    private readonly IApplicationDbContext _db = Substitute.For<IApplicationDbContext>();
    private readonly ICacheService _cache = Substitute.For<ICacheService>();
    private DeleteSettingCommandHandler CreateHandler() => new(_db, _cache);

    [Fact]
    public async Task Handle_ExistingSetting_DeletesAndInvalidatesCache()
    {
        var setting = SystemSetting.Create("app.name", "MyApp", SystemSetting.SettingType.String);
        var settingsSet = MockDbSetHelper.CreateMockDbSet<SystemSetting>([setting]);
        _db.SystemSettings.Returns(settingsSet);

        var result = await CreateHandler().Handle(new DeleteSettingCommand("app.name"));

        result.IsSuccess.Should().BeTrue();
        settingsSet.Received(1).Remove(setting);
        await _cache.Received(1).RemoveAsync("setting:app.name", Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_NotFound_ReturnsNotFound()
    {
        var dbSet = MockDbSetHelper.CreateMockDbSet<SystemSetting>([]);
        _db.SystemSettings.Returns(dbSet);

        var result = await CreateHandler().Handle(new DeleteSettingCommand("nonexistent"));

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("SETTING_NOT_FOUND");
    }
}
