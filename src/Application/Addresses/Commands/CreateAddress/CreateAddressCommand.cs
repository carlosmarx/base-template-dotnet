namespace BaseTemplate.Application.Addresses.Commands.CreateAddress;

public sealed record CreateAddressCommand(
    Guid CustomerId,
    string Street,
    string Number,
    string? Complement,
    string Neighborhood,
    string City,
    string State,
    string ZipCode,
    bool IsDefault);
