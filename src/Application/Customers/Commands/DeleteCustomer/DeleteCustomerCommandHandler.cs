using BaseTemplate.Application.Common.Interfaces;
using BaseTemplate.Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace BaseTemplate.Application.Customers.Commands.DeleteCustomer;

public sealed class DeleteCustomerCommandHandler(IApplicationDbContext db)
{
    public async Task<Result> Handle(
        DeleteCustomerCommand command, CancellationToken cancellationToken = default)
    {
        var customer = await db.Customers
            .FirstOrDefaultAsync(c => c.Id == command.Id, cancellationToken);

        if (customer is null)
            return Result.Failure(Error.NotFound("Customer", command.Id.ToString()));

        customer.Delete(command.DeletedBy);
        await db.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
