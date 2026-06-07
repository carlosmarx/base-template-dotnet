using BaseTemplate.Domain.Entities;
using System.Reflection;
using BaseTemplate.UnitTests.Application.Auth;

namespace BaseTemplate.UnitTests.Application.Roles;

internal static class RolesTestHelpers
{
    public static Role CreateRole(string name = "TestRole", bool isSystem = false)
    {
        var role = Role.Create(name, description: null, isSystem);
        SetId(role, Guid.NewGuid());
        return role;
    }

    public static Role CreateRoleWithUsers(string name = "RoleWithUsers", int userCount = 1)
    {
        var role = CreateRole(name);
        for (var i = 0; i < userCount; i++)
        {
            var user = AuthTestHelpers.CreateActiveUser(email: $"user{i}@test.com");
            AddUserRole(role, user);
        }
        return role;
    }

    public static Role CreateRoleWithPermissions(params Permission[] permissions)
    {
        var role = CreateRole();
        foreach (var permission in permissions)
            AddRolePermission(role, permission);
        return role;
    }

    public static Permission CreatePermission(string resource = "users", string action = "read")
    {
        var perm = Permission.Create(resource, action);
        SetId(perm, Guid.NewGuid());
        return perm;
    }

    private static void AddUserRole(Role role, User user)
    {
        var ur = UserRole.Create(user.Id, role.Id);
        typeof(UserRole).GetProperty("User", BindingFlags.Public | BindingFlags.Instance)!.SetValue(ur, user);
        typeof(UserRole).GetProperty("Role", BindingFlags.Public | BindingFlags.Instance)!.SetValue(ur, role);

        var collection = (ICollection<UserRole>)typeof(Role)
            .GetProperty("UserRoles", BindingFlags.Public | BindingFlags.Instance)!
            .GetValue(role)!;
        collection.Add(ur);
    }

    private static void AddRolePermission(Role role, Permission permission)
    {
        var rp = RolePermission.Create(role.Id, permission.Id);
        typeof(RolePermission).GetProperty("Permission", BindingFlags.Public | BindingFlags.Instance)!.SetValue(rp, permission);
        typeof(RolePermission).GetProperty("Role", BindingFlags.Public | BindingFlags.Instance)!.SetValue(rp, role);

        var collection = (ICollection<RolePermission>)typeof(Role)
            .GetProperty("RolePermissions", BindingFlags.Public | BindingFlags.Instance)!
            .GetValue(role)!;
        collection.Add(rp);
    }

    private static void SetId(object entity, Guid id) =>
        typeof(BaseTemplate.Domain.Abstractions.BaseEntity)
            .GetProperty("Id", BindingFlags.Public | BindingFlags.Instance)!
            .SetValue(entity, id);
}
