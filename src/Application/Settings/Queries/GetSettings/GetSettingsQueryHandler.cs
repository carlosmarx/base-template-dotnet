using BaseTemplate.Application.Common.Interfaces;
using BaseTemplate.Application.Common.Models;
using BaseTemplate.Application.Settings.Dtos;
using BaseTemplate.Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace BaseTemplate.Application.Settings.Queries.GetSettings;

public sealed class GetSettingsQueryHandler(IApplicationDbContext db)
{
    public async Task<Result<PagedResult<SettingResponse>>> Handle(
        GetSettingsQuery query, CancellationToken cancellationToken = default)
    {
        var q = db.SystemSettings.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(query.Pagination.Search))
            q = q.Where(s => s.Key.Contains(query.Pagination.Search));

        var total = await q.CountAsync(cancellationToken);

        q = query.Pagination.SortDirection == "asc"
            ? q.OrderBy(s => s.Key)
            : q.OrderByDescending(s => s.Key);

        var items = await q
            .Skip((query.Pagination.PageNumber - 1) * query.Pagination.PageSize)
            .Take(query.Pagination.PageSize)
            .Select(s => new SettingResponse(
                s.Id, s.Key,
                s.IsSecret ? "***" : s.Value,
                s.Type, s.IsSecret, s.CreatedAt, s.UpdatedAt))
            .ToListAsync(cancellationToken);

        return Result<PagedResult<SettingResponse>>.Success(
            new PagedResult<SettingResponse>(items, query.Pagination.PageNumber, query.Pagination.PageSize, total));
    }
}
