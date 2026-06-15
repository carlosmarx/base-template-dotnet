using BaseTemplate.Application.Addresses.Dtos;
using BaseTemplate.Application.Common.Interfaces;
using BaseTemplate.Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace BaseTemplate.Application.Addresses.Queries.GetAddressesByCustomer;

public sealed class GetAddressesByCustomerQueryHandler(IApplicationDbContext db)
{
    public async Task<Result<IReadOnlyList<AddressResponse>>> Handle(
        GetAddressesByCustomerQuery query, CancellationToken cancellationToken = default)
    {
        var customerExists = await db.Customers
            .AnyAsync(c => c.Id == query.CustomerId, cancellationToken);

        if (!customerExists)
            return Result<IReadOnlyList<AddressResponse>>.Failure(
                Error.NotFound("Customer", query.CustomerId.ToString()));

        var addresses = await db.Addresses.AsNoTracking()
            .Where(a => a.CustomerId == query.CustomerId)
            .OrderByDescending(a => a.IsDefault)
            .ThenByDescending(a => a.CreatedAt)
            .Select(a => new AddressResponse(
                a.Id, a.CustomerId, a.Street, a.Number,
                a.Complement, a.Neighborhood, a.City,
                a.State, a.ZipCode, a.IsDefault, a.CreatedAt))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<AddressResponse>>.Success(addresses);
    }
}
