using BaseTemplate.Application.Common.Interfaces;
using BaseTemplate.Application.Settings.Commands.CreateSetting;
using BaseTemplate.Domain.Entities;
using BaseTemplate.UnitTests.Application.Auth;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using NSubstitute;

namespace BaseTemplate.UnitTests.Application.Settings;

public sealed class CreateSettingCommandHandlerTests
{
    private readonly IApplicationDbContext _db = Substitute.For<IApplicationDbContext>();

    private CreateSettingCommandHandler CreateHandler() => new(_db);

    [Fact]
    public async Task Handle_ValidStringSetting_CreatesSuccessfully()
    {
        var settingsSet = CreateMockDbSet(new List<SystemSetting>());
        _db.SystemSettings.Returns(settingsSet);

        var result = await CreateHandler().Handle(
            new CreateSettingCommand("app.name", "MyApp", SystemSetting.SettingType.String, false));

        result.IsSuccess.Should().BeTrue();
        result.Value.Key.Should().Be("app.name");
        result.Value.Value.Should().Be("MyApp");
    }

    [Fact]
    public async Task Handle_InvalidIntValue_ReturnsTypeMismatch()
    {
        var settingsSet = CreateMockDbSet(new List<SystemSetting>());
        _db.SystemSettings.Returns(settingsSet);

        var result = await CreateHandler().Handle(
            new CreateSettingCommand("app.port", "not_a_number", SystemSetting.SettingType.Int, false));

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("SETTING_TYPE_MISMATCH");
    }

    [Fact]
    public async Task Handle_InvalidBoolValue_ReturnsTypeMismatch()
    {
        var settingsSet = CreateMockDbSet(new List<SystemSetting>());
        _db.SystemSettings.Returns(settingsSet);

        var result = await CreateHandler().Handle(
            new CreateSettingCommand("app.enabled", "yes", SystemSetting.SettingType.Bool, false));

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("SETTING_TYPE_MISMATCH");
    }

    [Fact]
    public async Task Handle_InvalidJsonValue_ReturnsTypeMismatch()
    {
        var settingsSet = CreateMockDbSet(new List<SystemSetting>());
        _db.SystemSettings.Returns(settingsSet);

        var result = await CreateHandler().Handle(
            new CreateSettingCommand("app.config", "not json {{{", SystemSetting.SettingType.Json, false));

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("SETTING_TYPE_MISMATCH");
    }

    [Fact]
    public async Task Handle_SecretSetting_MasksValueInResponse()
    {
        var settingsSet = CreateMockDbSet(new List<SystemSetting>());
        _db.SystemSettings.Returns(settingsSet);

        var result = await CreateHandler().Handle(
            new CreateSettingCommand("app.api-key", "secret123", SystemSetting.SettingType.String, true));

        result.IsSuccess.Should().BeTrue();
        result.Value.Value.Should().Be("***");
        result.Value.IsSecret.Should().BeTrue();
    }

    [Fact]
    public async Task Handle_DuplicateKey_ReturnsConflict()
    {
        var existing = SystemSetting.Create("app.name", "existing", SystemSetting.SettingType.String);
        var settingsSet = CreateMockDbSet(new List<SystemSetting> { existing });
        _db.SystemSettings.Returns(settingsSet);

        var result = await CreateHandler().Handle(
            new CreateSettingCommand("app.name", "new", SystemSetting.SettingType.String, false));

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("SETTING_KEY_EXISTS");
    }

    private static DbSet<T> CreateMockDbSet<T>(IList<T> data) where T : class
    {
        var queryable = data.AsQueryable();
        var dbSet = Substitute.For<DbSet<T>, IQueryable<T>, IAsyncEnumerable<T>>();

        ((IQueryable<T>)dbSet).Provider.Returns(new TestAsyncQueryProvider<T>(queryable.Provider));
        ((IQueryable<T>)dbSet).Expression.Returns(queryable.Expression);
        ((IQueryable<T>)dbSet).ElementType.Returns(queryable.ElementType);
        ((IQueryable<T>)dbSet).GetEnumerator().Returns(queryable.GetEnumerator());
        ((IAsyncEnumerable<T>)dbSet).GetAsyncEnumerator(Arg.Any<CancellationToken>())
            .Returns(new TestAsyncEnumerator<T>(queryable.GetEnumerator()));

        return dbSet;
    }
}
