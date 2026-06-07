using BaseTemplate.Application.Common.Interfaces;
using BaseTemplate.Application.Common.Models;
using BaseTemplate.Application.Permissions.Dtos;
using BaseTemplate.Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace BaseTemplate.Application.Permissions.Queries.GetPermissions;

public sealed class GetPermissionsQueryHandler(IApplicationDbContext db)
{
    public async Task<Result<PagedResult<PermissionResponse>>> Handle(
        GetPermissionsQuery query, CancellationToken cancellationToken = default)
    {
        var q = db.Permissions.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(query.Resource))
            q = q.Where(p => p.Resource == query.Resource.Trim().ToLowerInvariant());

        if (!string.IsNullOrWhiteSpace(query.Pagination.Search))
            q = q.Where(p => p.Code.Contains(query.Pagination.Search) ||
                             p.Resource.Contains(query.Pagination.Search));

        var total = await q.CountAsync(cancellationToken);

        q = (query.Pagination.SortBy?.ToLowerInvariant(), query.Pagination.SortDirection) switch
        {
            ("code", "asc") => q.OrderBy(p => p.Code),
            ("code", _) => q.OrderByDescending(p => p.Code),
            ("resource", "asc") => q.OrderBy(p => p.Resource).ThenBy(p => p.Action),
            ("resource", _) => q.OrderByDescending(p => p.Resource).ThenBy(p => p.Action),
            _ => q.OrderBy(p => p.Resource).ThenBy(p => p.Action)
        };

        var items = await q
            .Skip((query.Pagination.PageNumber - 1) * query.Pagination.PageSize)
            .Take(query.Pagination.PageSize)
            .Select(p => new PermissionResponse(p.Id, p.Code, p.Resource, p.Action, p.Description, p.IsSystem))
            .ToListAsync(cancellationToken);

        return Result<PagedResult<PermissionResponse>>.Success(
            new PagedResult<PermissionResponse>(items, query.Pagination.PageNumber, query.Pagination.PageSize, total));
    }
}
