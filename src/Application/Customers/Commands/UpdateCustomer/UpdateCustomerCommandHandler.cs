using BaseTemplate.Application.Common.Interfaces;
using BaseTemplate.Application.Customers.Dtos;
using BaseTemplate.Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace BaseTemplate.Application.Customers.Commands.UpdateCustomer;

public sealed class UpdateCustomerCommandHandler(IApplicationDbContext db)
{
    public async Task<Result<CustomerResponse>> Handle(
        UpdateCustomerCommand command, CancellationToken cancellationToken = default)
    {
        var customer = await db.Customers
            .Include(c => c.Addresses)
            .FirstOrDefaultAsync(c => c.Id == command.Id, cancellationToken);

        if (customer is null)
            return Result<CustomerResponse>.Failure(
                Error.NotFound("Customer", command.Id.ToString()));

        customer.Update(command.Name, command.Email, command.Phone, command.Notes);
        await db.SaveChangesAsync(cancellationToken);

        return Result<CustomerResponse>.Success(new CustomerResponse(
            customer.Id, customer.Name, customer.Email,
            customer.Phone, customer.Notes, customer.IsActive,
            customer.Addresses.Count, customer.CreatedAt));
    }
}
