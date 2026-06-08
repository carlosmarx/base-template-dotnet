using BaseTemplate.Application.Common.Interfaces;
using BaseTemplate.Application.Settings.Commands.UpdateSetting;
using BaseTemplate.Domain.Entities;
using BaseTemplate.UnitTests.Common;
using FluentAssertions;
using NSubstitute;

namespace BaseTemplate.UnitTests.Application.Settings;

public sealed class UpdateSettingCommandHandlerTests
{
    private readonly IApplicationDbContext _db = Substitute.For<IApplicationDbContext>();
    private readonly ICacheService _cache = Substitute.For<ICacheService>();
    private UpdateSettingCommandHandler CreateHandler() => new(_db, _cache);

    [Fact]
    public async Task Handle_ValidUpdate_UpdatesAndInvalidatesCache()
    {
        var setting = SystemSetting.Create("app.name", "Old", SystemSetting.SettingType.String);
        var dbSet = MockDbSetHelper.CreateMockDbSet<SystemSetting>([setting]);
        _db.SystemSettings.Returns(dbSet);

        var result = await CreateHandler().Handle(new UpdateSettingCommand("app.name", "New"));

        result.IsSuccess.Should().BeTrue();
        result.Value.Value.Should().Be("New");
        await _cache.Received(1).RemoveAsync("setting:app.name", Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_NotFound_ReturnsNotFound()
    {
        var dbSet = MockDbSetHelper.CreateMockDbSet<SystemSetting>([]);
        _db.SystemSettings.Returns(dbSet);

        var result = await CreateHandler().Handle(new UpdateSettingCommand("nonexistent", "value"));

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("SETTING_NOT_FOUND");
    }

    [Fact]
    public async Task Handle_TypeMismatchInt_ReturnsTypeMismatch()
    {
        var setting = SystemSetting.Create("app.port", "8080", SystemSetting.SettingType.Int);
        var dbSet = MockDbSetHelper.CreateMockDbSet<SystemSetting>([setting]);
        _db.SystemSettings.Returns(dbSet);

        var result = await CreateHandler().Handle(new UpdateSettingCommand("app.port", "not_a_number"));

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("SETTING_TYPE_MISMATCH");
    }

    [Fact]
    public async Task Handle_SecretSetting_MasksValueInResponse()
    {
        var setting = SystemSetting.Create("app.key", "secret", SystemSetting.SettingType.String, isSecret: true);
        var dbSet = MockDbSetHelper.CreateMockDbSet<SystemSetting>([setting]);
        _db.SystemSettings.Returns(dbSet);

        var result = await CreateHandler().Handle(new UpdateSettingCommand("app.key", "new-secret"));

        result.IsSuccess.Should().BeTrue();
        result.Value.Value.Should().Be("***");
    }
}
