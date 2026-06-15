using BaseTemplate.Domain.Abstractions;

namespace BaseTemplate.Domain.Entities;

public sealed class Customer : BaseEntity, IAuditable, ISoftDelete
{
    private Customer() { }

    public string Name { get; private set; } = string.Empty;
    public string? Email { get; private set; }
    public string? Phone { get; private set; }
    public string? Notes { get; private set; }
    public bool IsActive { get; private set; } = true;
    public bool IsDeleted { get; private set; }
    public DateTime? DeletedAt { get; private set; }
    public Guid? DeletedBy { get; private set; }

    public ICollection<Address> Addresses { get; private set; } = [];

    public static Customer Create(string name, string? email = null, string? phone = null, string? notes = null) =>
        new()
        {
            Name = name.Trim(),
            Email = email?.Trim().ToLowerInvariant(),
            Phone = phone?.Trim(),
            Notes = notes?.Trim()
        };

    public void Update(string name, string? email, string? phone, string? notes)
    {
        Name = name.Trim();
        Email = email?.Trim().ToLowerInvariant();
        Phone = phone?.Trim();
        Notes = notes?.Trim();
        UpdatedAt = DateTime.UtcNow;
    }

    public void Activate()
    {
        IsActive = true;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Deactivate()
    {
        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Delete(Guid deletedBy)
    {
        IsDeleted = true;
        DeletedAt = DateTime.UtcNow;
        DeletedBy = deletedBy;
    }
}
