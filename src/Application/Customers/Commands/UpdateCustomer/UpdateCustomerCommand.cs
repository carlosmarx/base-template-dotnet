namespace BaseTemplate.Application.Customers.Commands.UpdateCustomer;

public sealed record UpdateCustomerCommand(
    Guid Id,
    string Name,
    string? Email,
    string? Phone,
    string? Notes);
