namespace BaseTemplate.Application.Settings.Dtos;

public sealed record SettingResponse(
    Guid Id,
    string Key,
    string? Value,
    string Type,
    bool IsSecret,
    DateTime CreatedAt,
    DateTime? UpdatedAt);
