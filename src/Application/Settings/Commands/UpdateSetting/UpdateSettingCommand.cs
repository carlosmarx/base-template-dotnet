using BaseTemplate.Application.Settings.Dtos;
using BaseTemplate.Domain.Common;

namespace BaseTemplate.Application.Settings.Commands.UpdateSetting;

public sealed record UpdateSettingCommand(string Key, string? Value);
