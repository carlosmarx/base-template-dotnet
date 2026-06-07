using BaseTemplate.Application.Settings.Dtos;
using BaseTemplate.Domain.Common;

namespace BaseTemplate.Application.Settings.Commands.CreateSetting;

public sealed record CreateSettingCommand(string Key, string? Value, string Type, bool IsSecret);
