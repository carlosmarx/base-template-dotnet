using BaseTemplate.Domain.Abstractions;

namespace BaseTemplate.Domain.Entities;

public sealed class SystemSetting : BaseEntity
{
    private SystemSetting() { }

    public string Key { get; private set; } = string.Empty;
    public string? Value { get; private set; }
    public string Type { get; private set; } = SettingType.String;
    public bool IsSecret { get; private set; }

    public static class SettingType
    {
        public const string String = "string";
        public const string Int = "int";
        public const string Bool = "bool";
        public const string Json = "json";
    }

    public static SystemSetting Create(string key, string? value, string type, bool isSecret = false) =>
        new() { Key = key.Trim(), Value = value, Type = type, IsSecret = isSecret };

    public void UpdateValue(string? value)
    {
        Value = value;
        UpdatedAt = DateTime.UtcNow;
    }
}
