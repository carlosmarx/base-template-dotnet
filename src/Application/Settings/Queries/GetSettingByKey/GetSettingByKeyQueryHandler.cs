using BaseTemplate.Application.Common.Interfaces;
using BaseTemplate.Application.Settings.Dtos;
using BaseTemplate.Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace BaseTemplate.Application.Settings.Queries.GetSettingByKey;

public sealed class GetSettingByKeyQueryHandler(IApplicationDbContext db, ICacheService cache)
{
    public async Task<Result<SettingResponse>> Handle(
        GetSettingByKeyQuery query, CancellationToken cancellationToken = default)
    {
        var cacheKey = $"setting:{query.Key}";

        var cached = await cache.GetAsync<SettingResponse>(cacheKey, cancellationToken);
        if (cached is not null)
            return Result<SettingResponse>.Success(cached);

        var setting = await db.SystemSettings
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Key == query.Key, cancellationToken);

        if (setting is null)
            return Result<SettingResponse>.Failure(Error.NotFound("Setting", query.Key));

        var response = new SettingResponse(
            setting.Id, setting.Key,
            setting.IsSecret ? "***" : setting.Value,
            setting.Type, setting.IsSecret, setting.CreatedAt, setting.UpdatedAt);

        await cache.SetAsync(cacheKey, response, TimeSpan.FromMinutes(10), cancellationToken);

        return Result<SettingResponse>.Success(response);
    }
}
