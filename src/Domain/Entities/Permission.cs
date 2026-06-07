using BaseTemplate.Domain.Abstractions;

namespace BaseTemplate.Domain.Entities;

public sealed class Permission : BaseEntity
{
    private Permission() { }

    public string Code { get; private set; } = string.Empty;
    public string Resource { get; private set; } = string.Empty;
    public string Action { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public bool IsSystem { get; private set; }

    public ICollection<RolePermission> RolePermissions { get; private set; } = [];

    public static Permission Create(string resource, string action, string? description = null, bool isSystem = false) =>
        new()
        {
            Resource = resource.Trim().ToLowerInvariant(),
            Action = action.Trim().ToLowerInvariant(),
            Code = $"{resource.Trim().ToLowerInvariant()}.{action.Trim().ToLowerInvariant()}",
            Description = description?.Trim(),
            IsSystem = isSystem
        };

    public void UpdateDescription(string? description)
    {
        Description = description?.Trim();
        UpdatedAt = DateTime.UtcNow;
    }
}
