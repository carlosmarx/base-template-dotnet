using BaseTemplate.Domain.Entities;
using FluentAssertions;

namespace BaseTemplate.UnitTests.Domain;

public sealed class SystemSettingEntityTests
{
    [Fact]
    public void Create_ValidData_SetsProperties()
    {
        var s = SystemSetting.Create("app.name", "MyApp", SystemSetting.SettingType.String);

        s.Key.Should().Be("app.name");
        s.Value.Should().Be("MyApp");
        s.Type.Should().Be(SystemSetting.SettingType.String);
        s.IsSecret.Should().BeFalse();
    }

    [Fact]
    public void Create_Secret_SetsIsSecret()
    {
        var s = SystemSetting.Create("app.key", "secret", SystemSetting.SettingType.String, isSecret: true);
        s.IsSecret.Should().BeTrue();
    }

    [Fact]
    public void UpdateValue_ChangesValue()
    {
        var s = SystemSetting.Create("app.name", "Old", SystemSetting.SettingType.String);
        s.UpdateValue("New");
        s.Value.Should().Be("New");
    }
}
