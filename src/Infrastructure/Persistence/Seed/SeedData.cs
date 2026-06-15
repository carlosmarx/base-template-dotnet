using BaseTemplate.Application.Common.Interfaces;
using BaseTemplate.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BaseTemplate.Infrastructure.Persistence.Seed;

public static class SeedData
{
    public static readonly Guid AdminRoleId = new("00000000-0000-0000-0001-000000000001");
    public static readonly Guid OperatorRoleId = new("00000000-0000-0000-0001-000000000002");

    private static readonly string[] Resources = ["users", "roles", "permissions", "audit", "settings", "files", "customers", "addresses"];
    private static readonly string[] Actions = ["create", "read", "update", "delete"];

    public static async Task SeedAsync(IApplicationDbContext context, IPasswordHasher passwordHasher, ILogger logger)
    {
        await SeedPermissionsAsync(context, logger);
        await SeedRolesAsync(context, logger);
        await SeedAdminUserAsync(context, passwordHasher, logger);
    }

    private static async Task SeedPermissionsAsync(IApplicationDbContext context, ILogger logger)
    {
        var existingCodes = await context.Permissions.Select(p => p.Code).ToListAsync();

        var toAdd = new List<Permission>();
        foreach (var resource in Resources)
        {
            foreach (var action in Actions)
            {
                var code = $"{resource}.{action}";
                if (!existingCodes.Contains(code))
                    toAdd.Add(Permission.Create(resource, action, isSystem: true));
            }
        }

        // Extra permissions
        if (!existingCodes.Contains("users.reset-password"))
            toAdd.Add(Permission.Create("users", "reset-password", "Resetar senha de usuário", isSystem: true));

        if (toAdd.Count > 0)
        {
            await context.Permissions.AddRangeAsync(toAdd);
            await context.SaveChangesAsync();
            logger.LogInformation("Seeded {Count} permissions.", toAdd.Count);
        }
    }

    private static async Task SeedRolesAsync(IApplicationDbContext context, ILogger logger)
    {
        if (!await context.Roles.AnyAsync(r => r.Id == AdminRoleId))
        {
            var adminRole = Role.Create("Administrator", "Acesso total ao sistema", isSystem: true);
            SetRoleId(adminRole, AdminRoleId);
            await context.Roles.AddAsync(adminRole);
            logger.LogInformation("Seeded role: Administrator.");
        }

        if (!await context.Roles.AnyAsync(r => r.Id == OperatorRoleId))
        {
            var opRole = Role.Create("Operator", "Acesso operacional básico", isSystem: false);
            SetRoleId(opRole, OperatorRoleId);
            await context.Roles.AddAsync(opRole);
            logger.LogInformation("Seeded role: Operator.");
        }

        await context.SaveChangesAsync();

        // Grant all permissions to Administrator
        var allPermissions = await context.Permissions.Select(p => p.Id).ToListAsync();
        var existing = await context.RolePermissions
            .Where(rp => rp.RoleId == AdminRoleId)
            .Select(rp => rp.PermissionId)
            .ToListAsync();

        var toAdd = allPermissions
            .Except(existing)
            .Select(pid => RolePermission.Create(AdminRoleId, pid))
            .ToList();

        if (toAdd.Count > 0)
        {
            await context.RolePermissions.AddRangeAsync(toAdd);
            await context.SaveChangesAsync();
        }
    }

    private static async Task SeedAdminUserAsync(IApplicationDbContext context, IPasswordHasher passwordHasher, ILogger logger)
    {
        if (await context.Users.IgnoreQueryFilters().AnyAsync(u => u.Email == "admin@template.local"))
            return;

        var admin = User.Create("Admin", "Sistema", "admin@template.local",
            passwordHasher.Hash("Admin@123456!"));

        await context.Users.AddAsync(admin);
        await context.SaveChangesAsync();

        await context.UserRoles.AddAsync(UserRole.Create(admin.Id, AdminRoleId));
        await context.SaveChangesAsync();

        logger.LogInformation("Seeded admin user: admin@template.local.");
    }

    private static void SetRoleId(Role role, Guid id)
    {
        // Use reflection to set the protected Id for deterministic seed IDs
        var prop = typeof(BaseTemplate.Domain.Abstractions.BaseEntity)
            .GetProperty("Id", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
        prop?.SetValue(role, id);
    }
}
