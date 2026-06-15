namespace BaseTemplate.Application.Addresses.Commands.DeleteAddress;

public sealed record DeleteAddressCommand(Guid Id, Guid CustomerId);
