using BaseTemplate.Application.Common.Interfaces;
using BaseTemplate.Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace BaseTemplate.Application.Settings.Commands.DeleteSetting;

public sealed class DeleteSettingCommandHandler(IApplicationDbContext db, ICacheService cache)
{
    public async Task<Result> Handle(
        DeleteSettingCommand command, CancellationToken cancellationToken = default)
    {
        var setting = await db.SystemSettings
            .FirstOrDefaultAsync(s => s.Key == command.Key, cancellationToken);

        if (setting is null)
            return Result.Failure(Error.NotFound("Setting", command.Key));

        db.SystemSettings.Remove(setting);
        await db.SaveChangesAsync(cancellationToken);
        await cache.RemoveAsync($"setting:{setting.Key}", cancellationToken);

        return Result.Success();
    }
}
