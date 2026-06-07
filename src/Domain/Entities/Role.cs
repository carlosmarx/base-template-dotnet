using BaseTemplate.Domain.Abstractions;

namespace BaseTemplate.Domain.Entities;

public sealed class Role : BaseEntity
{
    private Role() { }

    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public bool IsSystem { get; private set; }

    public ICollection<UserRole> UserRoles { get; private set; } = [];
    public ICollection<RolePermission> RolePermissions { get; private set; } = [];

    public static Role Create(string name, string? description = null, bool isSystem = false) =>
        new() { Name = name.Trim(), Description = description?.Trim(), IsSystem = isSystem };

    public void Update(string name, string? description)
    {
        Name = name.Trim();
        Description = description?.Trim();
        UpdatedAt = DateTime.UtcNow;
    }
}
