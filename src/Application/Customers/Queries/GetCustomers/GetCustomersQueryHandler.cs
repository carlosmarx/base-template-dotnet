using BaseTemplate.Application.Common.Interfaces;
using BaseTemplate.Application.Common.Models;
using BaseTemplate.Application.Customers.Dtos;
using BaseTemplate.Domain.Common;
using BaseTemplate.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BaseTemplate.Application.Customers.Queries.GetCustomers;

public sealed class GetCustomersQueryHandler(IApplicationDbContext db)
{
    private static readonly HashSet<string> ValidSortFields = ["name", "email", "createdat"];

    public async Task<Result<PagedResult<CustomerResponse>>> Handle(
        GetCustomersQuery query, CancellationToken cancellationToken = default)
    {
        if (query.Pagination.SortBy is not null &&
            !ValidSortFields.Contains(query.Pagination.SortBy.ToLowerInvariant()))
            return Result<PagedResult<CustomerResponse>>.Failure(
                Error.BusinessRule("INVALID_SORT_FIELD",
                    $"Campo de ordenação '{query.Pagination.SortBy}' inválido. Valores aceitos: {string.Join(", ", ValidSortFields)}."));

        IQueryable<Customer> q = db.Customers.AsNoTracking()
            .Include(c => c.Addresses);

        if (query.IsActive.HasValue)
            q = q.Where(c => c.IsActive == query.IsActive.Value);

        if (!string.IsNullOrWhiteSpace(query.Pagination.Search))
        {
            var search = query.Pagination.Search.ToLowerInvariant();
            q = q.Where(c => c.Name.ToLower().Contains(search) ||
                              (c.Email != null && c.Email.Contains(search)) ||
                              (c.Phone != null && c.Phone.Contains(search)));
        }

        var total = await q.CountAsync(cancellationToken);

        q = (query.Pagination.SortBy?.ToLowerInvariant(), query.Pagination.SortDirection) switch
        {
            ("name", "asc") => q.OrderBy(c => c.Name),
            ("name", _) => q.OrderByDescending(c => c.Name),
            ("email", "asc") => q.OrderBy(c => c.Email),
            ("email", _) => q.OrderByDescending(c => c.Email),
            ("createdat", "asc") => q.OrderBy(c => c.CreatedAt),
            _ => q.OrderByDescending(c => c.CreatedAt)
        };

        var items = await q
            .Skip((query.Pagination.PageNumber - 1) * query.Pagination.PageSize)
            .Take(query.Pagination.PageSize)
            .Select(c => new CustomerResponse(
                c.Id, c.Name, c.Email, c.Phone, c.Notes,
                c.IsActive, c.Addresses.Count, c.CreatedAt))
            .ToListAsync(cancellationToken);

        return Result<PagedResult<CustomerResponse>>.Success(
            new PagedResult<CustomerResponse>(items, query.Pagination.PageNumber, query.Pagination.PageSize, total));
    }
}
