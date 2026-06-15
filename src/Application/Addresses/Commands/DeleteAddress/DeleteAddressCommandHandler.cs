using BaseTemplate.Application.Common.Interfaces;
using BaseTemplate.Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace BaseTemplate.Application.Addresses.Commands.DeleteAddress;

public sealed class DeleteAddressCommandHandler(IApplicationDbContext db)
{
    public async Task<Result> Handle(
        DeleteAddressCommand command, CancellationToken cancellationToken = default)
    {
        var address = await db.Addresses
            .FirstOrDefaultAsync(a => a.Id == command.Id && a.CustomerId == command.CustomerId, cancellationToken);

        if (address is null)
            return Result.Failure(Error.NotFound("Address", command.Id.ToString()));

        db.Addresses.Remove(address);
        await db.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
