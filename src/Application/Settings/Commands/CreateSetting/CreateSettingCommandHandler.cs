using System.Text.Json;
using BaseTemplate.Application.Common.Interfaces;
using BaseTemplate.Application.Settings.Dtos;
using BaseTemplate.Domain.Common;
using BaseTemplate.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BaseTemplate.Application.Settings.Commands.CreateSetting;

public sealed class CreateSettingCommandHandler(IApplicationDbContext db)
{
    public async Task<Result<SettingResponse>> Handle(
        CreateSettingCommand command, CancellationToken cancellationToken = default)
    {
        var keyExists = await db.SystemSettings
            .AnyAsync(s => s.Key == command.Key.Trim(), cancellationToken);

        if (keyExists)
            return Result<SettingResponse>.Failure(
                Error.Conflict("SETTING_KEY_EXISTS", $"Já existe uma configuração com a chave '{command.Key}'."));

        var typeError = ValidateValueType(command.Value, command.Type);
        if (typeError is not null)
            return Result<SettingResponse>.Failure(typeError);

        var setting = SystemSetting.Create(command.Key, command.Value, command.Type, command.IsSecret);
        db.SystemSettings.Add(setting);
        await db.SaveChangesAsync(cancellationToken);

        return Result<SettingResponse>.Success(new SettingResponse(
            setting.Id, setting.Key,
            setting.IsSecret ? "***" : setting.Value,
            setting.Type, setting.IsSecret, setting.CreatedAt, setting.UpdatedAt));
    }

    internal static Error? ValidateValueType(string? value, string type)
    {
        if (value is null) return null;

        return type switch
        {
            SystemSetting.SettingType.Int when !int.TryParse(value, out _) =>
                Error.BusinessRule("SETTING_TYPE_MISMATCH", $"O valor '{value}' não é um inteiro válido."),
            SystemSetting.SettingType.Bool when !bool.TryParse(value, out _) =>
                Error.BusinessRule("SETTING_TYPE_MISMATCH", $"O valor '{value}' não é um booleano válido (true/false)."),
            SystemSetting.SettingType.Json when !IsValidJson(value) =>
                Error.BusinessRule("SETTING_TYPE_MISMATCH", $"O valor não é um JSON válido."),
            _ => null
        };
    }

    private static bool IsValidJson(string value)
    {
        try { JsonDocument.Parse(value); return true; }
        catch { return false; }
    }
}
