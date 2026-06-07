using BaseTemplate.Application.Common.Interfaces;
using BaseTemplate.Application.Common.Models;
using BaseTemplate.Application.Users.Dtos;
using BaseTemplate.Domain.Common;
using BaseTemplate.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BaseTemplate.Application.Users.Queries.GetUsers;

public sealed class GetUsersQueryHandler(IApplicationDbContext db)
{
    private static readonly HashSet<string> ValidSortFields = ["name", "email", "createdat", "lastloginat"];

    public async Task<Result<PagedResult<UserResponse>>> Handle(
        GetUsersQuery query, CancellationToken cancellationToken = default)
    {
        if (query.Pagination.SortBy is not null &&
            !ValidSortFields.Contains(query.Pagination.SortBy.ToLowerInvariant()))
            return Result<PagedResult<UserResponse>>.Failure(
                Error.BusinessRule("INVALID_SORT_FIELD", $"Campo de ordenação '{query.Pagination.SortBy}' inválido. Valores aceitos: {string.Join(", ", ValidSortFields)}."));

        IQueryable<User> q = db.Users.AsNoTracking()
            .Include(u => u.UserRoles).ThenInclude(ur => ur.Role);

        if (query.IsActive.HasValue)
            q = q.Where(u => u.IsActive == query.IsActive.Value);

        if (!string.IsNullOrWhiteSpace(query.Pagination.Search))
        {
            var search = query.Pagination.Search.ToLowerInvariant();
            q = q.Where(u => u.FirstName.ToLower().Contains(search) ||
                              u.LastName.ToLower().Contains(search) ||
                              u.Email.Contains(search));
        }

        var total = await q.CountAsync(cancellationToken);

        q = (query.Pagination.SortBy?.ToLowerInvariant(), query.Pagination.SortDirection) switch
        {
            ("name", "asc") => q.OrderBy(u => u.FirstName).ThenBy(u => u.LastName),
            ("name", _) => q.OrderByDescending(u => u.FirstName).ThenByDescending(u => u.LastName),
            ("email", "asc") => q.OrderBy(u => u.Email),
            ("email", _) => q.OrderByDescending(u => u.Email),
            ("lastloginat", "asc") => q.OrderBy(u => u.LastLoginAt),
            ("lastloginat", _) => q.OrderByDescending(u => u.LastLoginAt),
            ("createdat", "asc") => q.OrderBy(u => u.CreatedAt),
            _ => q.OrderByDescending(u => u.CreatedAt)
        };

        var items = await q
            .Skip((query.Pagination.PageNumber - 1) * query.Pagination.PageSize)
            .Take(query.Pagination.PageSize)
            .Select(u => new UserResponse(
                u.Id, u.FirstName, u.LastName, u.FirstName + " " + u.LastName,
                u.Email, u.IsActive, u.LastLoginAt,
                u.UserRoles.Select(ur => new UserRoleDto(ur.Role.Id, ur.Role.Name)).ToList(),
                u.CreatedAt))
            .ToListAsync(cancellationToken);

        return Result<PagedResult<UserResponse>>.Success(
            new PagedResult<UserResponse>(items, query.Pagination.PageNumber, query.Pagination.PageSize, total));
    }
}
