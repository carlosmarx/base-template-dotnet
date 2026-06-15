using BaseTemplate.Application.Addresses.Dtos;
using BaseTemplate.Application.Common.Interfaces;
using BaseTemplate.Domain.Common;
using BaseTemplate.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BaseTemplate.Application.Addresses.Commands.CreateAddress;

public sealed class CreateAddressCommandHandler(IApplicationDbContext db)
{
    public async Task<Result<AddressResponse>> Handle(
        CreateAddressCommand command, CancellationToken cancellationToken = default)
    {
        var customerExists = await db.Customers
            .AnyAsync(c => c.Id == command.CustomerId, cancellationToken);

        if (!customerExists)
            return Result<AddressResponse>.Failure(
                Error.NotFound("Customer", command.CustomerId.ToString()));

        if (command.IsDefault)
        {
            var currentDefaults = await db.Addresses
                .Where(a => a.CustomerId == command.CustomerId && a.IsDefault)
                .ToListAsync(cancellationToken);

            foreach (var addr in currentDefaults)
                addr.UnsetDefault();
        }

        var address = Address.Create(
            command.CustomerId, command.Street, command.Number,
            command.Neighborhood, command.City, command.State,
            command.ZipCode, command.Complement, command.IsDefault);

        db.Addresses.Add(address);
        await db.SaveChangesAsync(cancellationToken);

        return Result<AddressResponse>.Success(new AddressResponse(
            address.Id, address.CustomerId, address.Street, address.Number,
            address.Complement, address.Neighborhood, address.City,
            address.State, address.ZipCode, address.IsDefault, address.CreatedAt));
    }
}
