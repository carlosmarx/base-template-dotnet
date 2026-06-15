namespace BaseTemplate.Application.Customers.Dtos;

public sealed record CustomerResponse(
    Guid Id,
    string Name,
    string? Email,
    string? Phone,
    string? Notes,
    bool IsActive,
    int AddressCount,
    DateTime CreatedAt);
