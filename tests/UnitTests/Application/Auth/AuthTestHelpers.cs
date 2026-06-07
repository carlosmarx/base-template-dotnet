using BaseTemplate.Domain.Entities;
using System.Reflection;

namespace BaseTemplate.UnitTests.Application.Auth;

internal static class AuthTestHelpers
{
    public static User CreateActiveUser(
        string email = "user@test.com",
        string passwordHash = "hashed",
        bool isActive = true,
        IEnumerable<(Role role, IEnumerable<Permission> permissions)>? rolesWithPermissions = null)
    {
        var user = User.Create("Test", "User", email, passwordHash);
        if (!isActive) user.Deactivate();

        if (rolesWithPermissions is not null)
        {
            foreach (var (role, permissions) in rolesWithPermissions)
            {
                foreach (var permission in permissions)
                    AddRolePermission(role, permission);

                AddUserRole(user, role);
            }
        }

        return user;
    }

    public static Role CreateRole(string name = "TestRole")
    {
        var role = Role.Create(name);
        SetId(role, Guid.NewGuid());
        return role;
    }

    public static Permission CreatePermission(string resource = "users", string action = "read")
    {
        var perm = Permission.Create(resource, action);
        SetId(perm, Guid.NewGuid());
        return perm;
    }

    public static RefreshToken CreateActiveRefreshToken(Guid userId, string tokenHash = "hash123")
    {
        var token = RefreshToken.Create(userId, tokenHash, DateTime.UtcNow.AddDays(7));
        SetId(token, Guid.NewGuid());
        return token;
    }

    public static RefreshToken CreateRevokedRefreshToken(Guid userId, string tokenHash = "revoked_hash")
    {
        var token = CreateActiveRefreshToken(userId, tokenHash);
        token.Revoke("127.0.0.1");
        return token;
    }

    public static RefreshToken CreateExpiredRefreshToken(Guid userId, string tokenHash = "expired_hash")
    {
        var token = RefreshToken.Create(userId, tokenHash, DateTime.UtcNow.AddDays(-1));
        SetId(token, Guid.NewGuid());
        return token;
    }

    private static void AddUserRole(User user, Role role)
    {
        var ur = UserRole.Create(user.Id, role.Id);
        SetUserRoleNavigation(ur, user, role);

        var collection = (ICollection<UserRole>)typeof(User)
            .GetProperty("UserRoles", BindingFlags.Public | BindingFlags.Instance)!
            .GetValue(user)!;
        collection.Add(ur);
    }

    private static void AddRolePermission(Role role, Permission permission)
    {
        var rp = RolePermission.Create(role.Id, permission.Id);
        SetRolePermissionNavigation(rp, role, permission);

        var collection = (ICollection<RolePermission>)typeof(Role)
            .GetProperty("RolePermissions", BindingFlags.Public | BindingFlags.Instance)!
            .GetValue(role)!;
        collection.Add(rp);
    }

    private static void SetId(object entity, Guid id)
    {
        typeof(BaseTemplate.Domain.Abstractions.BaseEntity)
            .GetProperty("Id", BindingFlags.Public | BindingFlags.Instance)!
            .SetValue(entity, id);
    }

    private static void SetUserRoleNavigation(UserRole ur, User user, Role role)
    {
        typeof(UserRole).GetProperty("User", BindingFlags.Public | BindingFlags.Instance)!.SetValue(ur, user);
        typeof(UserRole).GetProperty("Role", BindingFlags.Public | BindingFlags.Instance)!.SetValue(ur, role);
    }

    private static void SetRolePermissionNavigation(RolePermission rp, Role role, Permission permission)
    {
        typeof(RolePermission).GetProperty("Role", BindingFlags.Public | BindingFlags.Instance)!.SetValue(rp, role);
        typeof(RolePermission).GetProperty("Permission", BindingFlags.Public | BindingFlags.Instance)!.SetValue(rp, permission);
    }
}
