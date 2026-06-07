using BaseTemplate.Application.Common.Interfaces;
using BaseTemplate.Application.Common.Models;
using BaseTemplate.Application.Roles.Dtos;
using BaseTemplate.Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace BaseTemplate.Application.Roles.Queries.GetRoles;

public sealed class GetRolesQueryHandler(IApplicationDbContext db)
{
    public async Task<Result<PagedResult<RoleResponse>>> Handle(
        GetRolesQuery query, CancellationToken cancellationToken = default)
    {
        var q = db.Roles.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(query.Pagination.Search))
            q = q.Where(r => r.Name.Contains(query.Pagination.Search));

        var total = await q.CountAsync(cancellationToken);

        q = (query.Pagination.SortBy?.ToLowerInvariant(), query.Pagination.SortDirection) switch
        {
            ("name", "asc") => q.OrderBy(r => r.Name),
            ("name", _) => q.OrderByDescending(r => r.Name),
            ("createdat", "asc") => q.OrderBy(r => r.CreatedAt),
            _ => q.OrderByDescending(r => r.CreatedAt)
        };

        var items = await q
            .Skip((query.Pagination.PageNumber - 1) * query.Pagination.PageSize)
            .Take(query.Pagination.PageSize)
            .Select(r => new RoleResponse(
                r.Id,
                r.Name,
                r.Description,
                r.IsSystem,
                r.RolePermissions.Count,
                r.UserRoles.Count,
                r.CreatedAt))
            .ToListAsync(cancellationToken);

        return Result<PagedResult<RoleResponse>>.Success(
            new PagedResult<RoleResponse>(items, query.Pagination.PageNumber, query.Pagination.PageSize, total));
    }
}
