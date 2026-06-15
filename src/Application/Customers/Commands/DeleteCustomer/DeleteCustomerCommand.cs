namespace BaseTemplate.Application.Customers.Commands.DeleteCustomer;

public sealed record DeleteCustomerCommand(Guid Id, Guid DeletedBy);
