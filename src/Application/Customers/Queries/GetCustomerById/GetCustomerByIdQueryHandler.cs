using BaseTemplate.Application.Common.Interfaces;
using BaseTemplate.Application.Customers.Dtos;
using BaseTemplate.Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace BaseTemplate.Application.Customers.Queries.GetCustomerById;

public sealed class GetCustomerByIdQueryHandler(IApplicationDbContext db)
{
    public async Task<Result<CustomerResponse>> Handle(
        GetCustomerByIdQuery query, CancellationToken cancellationToken = default)
    {
        var customer = await db.Customers.AsNoTracking()
            .Include(c => c.Addresses)
            .FirstOrDefaultAsync(c => c.Id == query.Id, cancellationToken);

        if (customer is null)
            return Result<CustomerResponse>.Failure(
                Error.NotFound("Customer", query.Id.ToString()));

        return Result<CustomerResponse>.Success(new CustomerResponse(
            customer.Id, customer.Name, customer.Email,
            customer.Phone, customer.Notes, customer.IsActive,
            customer.Addresses.Count, customer.CreatedAt));
    }
}
