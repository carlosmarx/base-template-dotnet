using System.Reflection;
using BaseTemplate.Application.Auth.Commands.Login;
using BaseTemplate.Application.Auth.Commands.Logout;
using BaseTemplate.Application.Auth.Commands.Refresh;
using BaseTemplate.Application.Auth.Commands.Revoke;
using BaseTemplate.Application.Auth.Queries.GetCurrentUser;
using BaseTemplate.Application.Common.Settings;
using BaseTemplate.Application.Permissions.Commands.CreatePermission;
using BaseTemplate.Application.Permissions.Commands.UpdatePermission;
using BaseTemplate.Application.Permissions.Queries.GetPermissionById;
using BaseTemplate.Application.Permissions.Queries.GetPermissions;
using BaseTemplate.Application.Roles.Commands.CreateRole;
using BaseTemplate.Application.Roles.Commands.DeleteRole;
using BaseTemplate.Application.Roles.Commands.SetRolePermissions;
using BaseTemplate.Application.Roles.Commands.SetRoleUsers;
using BaseTemplate.Application.Roles.Commands.UpdateRole;
using BaseTemplate.Application.Roles.Queries.GetRoleById;
using BaseTemplate.Application.Roles.Queries.GetRoles;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace BaseTemplate.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

        // Auth
        services.AddScoped<LoginCommandHandler>();
        services.AddScoped<LogoutCommandHandler>();
        services.AddScoped<RefreshTokenCommandHandler>();
        services.AddScoped<RevokeTokenCommandHandler>();
        services.AddScoped<GetCurrentUserQueryHandler>();

        // Roles
        services.AddScoped<GetRolesQueryHandler>();
        services.AddScoped<GetRoleByIdQueryHandler>();
        services.AddScoped<CreateRoleCommandHandler>();
        services.AddScoped<UpdateRoleCommandHandler>();
        services.AddScoped<DeleteRoleCommandHandler>();
        services.AddScoped<SetRolePermissionsCommandHandler>();
        services.AddScoped<SetRoleUsersCommandHandler>();

        // Permissions
        services.AddScoped<GetPermissionsQueryHandler>();
        services.AddScoped<GetPermissionByIdQueryHandler>();
        services.AddScoped<CreatePermissionCommandHandler>();
        services.AddScoped<UpdatePermissionCommandHandler>();

        return services;
    }

    public static IServiceCollection AddApplicationSettings(
        this IServiceCollection services,
        Microsoft.Extensions.Configuration.IConfiguration configuration)
    {
        services.Configure<SecuritySettings>(configuration.GetSection("Security"));
        return services;
    }
}
