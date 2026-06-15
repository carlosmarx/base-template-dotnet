namespace BaseTemplate.Application.Addresses.Commands.UpdateAddress;

public sealed record UpdateAddressCommand(
    Guid Id,
    Guid CustomerId,
    string Street,
    string Number,
    string? Complement,
    string Neighborhood,
    string City,
    string State,
    string ZipCode,
    bool IsDefault);
