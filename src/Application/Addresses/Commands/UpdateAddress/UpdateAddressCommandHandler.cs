using BaseTemplate.Application.Addresses.Dtos;
using BaseTemplate.Application.Common.Interfaces;
using BaseTemplate.Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace BaseTemplate.Application.Addresses.Commands.UpdateAddress;

public sealed class UpdateAddressCommandHandler(IApplicationDbContext db)
{
    public async Task<Result<AddressResponse>> Handle(
        UpdateAddressCommand command, CancellationToken cancellationToken = default)
    {
        var address = await db.Addresses
            .FirstOrDefaultAsync(a => a.Id == command.Id && a.CustomerId == command.CustomerId, cancellationToken);

        if (address is null)
            return Result<AddressResponse>.Failure(
                Error.NotFound("Address", command.Id.ToString()));

        if (command.IsDefault)
        {
            var currentDefaults = await db.Addresses
                .Where(a => a.CustomerId == command.CustomerId && a.IsDefault && a.Id != command.Id)
                .ToListAsync(cancellationToken);

            foreach (var addr in currentDefaults)
                addr.UnsetDefault();
        }

        address.Update(command.Street, command.Number, command.Neighborhood,
            command.City, command.State, command.ZipCode, command.Complement, command.IsDefault);

        await db.SaveChangesAsync(cancellationToken);

        return Result<AddressResponse>.Success(new AddressResponse(
            address.Id, address.CustomerId, address.Street, address.Number,
            address.Complement, address.Neighborhood, address.City,
            address.State, address.ZipCode, address.IsDefault, address.CreatedAt));
    }
}
