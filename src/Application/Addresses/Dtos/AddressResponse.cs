namespace BaseTemplate.Application.Addresses.Dtos;

public sealed record AddressResponse(
    Guid Id,
    Guid CustomerId,
    string Street,
    string Number,
    string? Complement,
    string Neighborhood,
    string City,
    string State,
    string ZipCode,
    bool IsDefault,
    DateTime CreatedAt);
