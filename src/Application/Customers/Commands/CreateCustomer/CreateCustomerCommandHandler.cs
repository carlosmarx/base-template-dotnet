using BaseTemplate.Application.Common.Interfaces;
using BaseTemplate.Application.Customers.Dtos;
using BaseTemplate.Domain.Common;
using BaseTemplate.Domain.Entities;

namespace BaseTemplate.Application.Customers.Commands.CreateCustomer;

public sealed class CreateCustomerCommandHandler(IApplicationDbContext db)
{
    public async Task<Result<CustomerResponse>> Handle(
        CreateCustomerCommand command, CancellationToken cancellationToken = default)
    {
        var customer = Customer.Create(command.Name, command.Email, command.Phone, command.Notes);

        db.Customers.Add(customer);
        await db.SaveChangesAsync(cancellationToken);

        return Result<CustomerResponse>.Success(new CustomerResponse(
            customer.Id, customer.Name, customer.Email,
            customer.Phone, customer.Notes, true, 0, customer.CreatedAt));
    }
}
