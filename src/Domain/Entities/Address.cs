using BaseTemplate.Domain.Abstractions;

namespace BaseTemplate.Domain.Entities;

public sealed class Address : BaseEntity, IAuditable
{
    private Address() { }

    public Guid CustomerId { get; private set; }
    public Customer Customer { get; private set; } = null!;

    public string Street { get; private set; } = string.Empty;
    public string Number { get; private set; } = string.Empty;
    public string? Complement { get; private set; }
    public string Neighborhood { get; private set; } = string.Empty;
    public string City { get; private set; } = string.Empty;
    public string State { get; private set; } = string.Empty;
    public string ZipCode { get; private set; } = string.Empty;
    public bool IsDefault { get; private set; }

    public static Address Create(
        Guid customerId,
        string street,
        string number,
        string neighborhood,
        string city,
        string state,
        string zipCode,
        string? complement = null,
        bool isDefault = false) =>
        new()
        {
            CustomerId = customerId,
            Street = street.Trim(),
            Number = number.Trim(),
            Complement = complement?.Trim(),
            Neighborhood = neighborhood.Trim(),
            City = city.Trim(),
            State = state.Trim(),
            ZipCode = zipCode.Trim(),
            IsDefault = isDefault
        };

    public void Update(
        string street,
        string number,
        string neighborhood,
        string city,
        string state,
        string zipCode,
        string? complement,
        bool isDefault)
    {
        Street = street.Trim();
        Number = number.Trim();
        Complement = complement?.Trim();
        Neighborhood = neighborhood.Trim();
        City = city.Trim();
        State = state.Trim();
        ZipCode = zipCode.Trim();
        IsDefault = isDefault;
        UpdatedAt = DateTime.UtcNow;
    }

    public void SetAsDefault()
    {
        IsDefault = true;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UnsetDefault()
    {
        IsDefault = false;
        UpdatedAt = DateTime.UtcNow;
    }
}
