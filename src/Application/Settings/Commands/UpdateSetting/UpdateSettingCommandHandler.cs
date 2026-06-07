using BaseTemplate.Application.Common.Interfaces;
using BaseTemplate.Application.Settings.Commands.CreateSetting;
using BaseTemplate.Application.Settings.Dtos;
using BaseTemplate.Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace BaseTemplate.Application.Settings.Commands.UpdateSetting;

public sealed class UpdateSettingCommandHandler(IApplicationDbContext db, ICacheService cache)
{
    public async Task<Result<SettingResponse>> Handle(
        UpdateSettingCommand command, CancellationToken cancellationToken = default)
    {
        var setting = await db.SystemSettings
            .FirstOrDefaultAsync(s => s.Key == command.Key, cancellationToken);

        if (setting is null)
            return Result<SettingResponse>.Failure(Error.NotFound("Setting", command.Key));

        var typeError = CreateSettingCommandHandler.ValidateValueType(command.Value, setting.Type);
        if (typeError is not null)
            return Result<SettingResponse>.Failure(typeError);

        setting.UpdateValue(command.Value);
        await db.SaveChangesAsync(cancellationToken);
        await cache.RemoveAsync($"setting:{setting.Key}", cancellationToken);

        return Result<SettingResponse>.Success(new SettingResponse(
            setting.Id, setting.Key,
            setting.IsSecret ? "***" : setting.Value,
            setting.Type, setting.IsSecret, setting.CreatedAt, setting.UpdatedAt));
    }
}
