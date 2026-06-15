using System.Reflection;
using BaseTemplate.Application.Auth.Commands.Login;
using BaseTemplate.Application.Auth.Commands.Logout;
using BaseTemplate.Application.Auth.Commands.Refresh;
using BaseTemplate.Application.Auth.Commands.Revoke;
using BaseTemplate.Application.Auth.Queries.GetCurrentUser;
using BaseTemplate.Application.Common.Settings;
using BaseTemplate.Application.Files.Commands.DeleteFile;
using BaseTemplate.Application.Files.Commands.UploadFile;
using BaseTemplate.Application.Files.Queries.GetFile;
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
using BaseTemplate.Application.Settings.Commands.CreateSetting;
using BaseTemplate.Application.Settings.Commands.DeleteSetting;
using BaseTemplate.Application.Settings.Commands.UpdateSetting;
using BaseTemplate.Application.Settings.Queries.GetSettingByKey;
using BaseTemplate.Application.Settings.Queries.GetSettings;
using BaseTemplate.Application.Users.Commands.CreateUser;
using BaseTemplate.Application.Users.Commands.DeleteUser;
using BaseTemplate.Application.Users.Commands.ResetPassword;
using BaseTemplate.Application.Users.Commands.SetUserStatus;
using BaseTemplate.Application.Users.Commands.UpdateUser;
using BaseTemplate.Application.Users.Queries.GetUserById;
using BaseTemplate.Application.Audit.Queries.GetAuditLogs;
using BaseTemplate.Application.Users.Queries.GetUsers;
using BaseTemplate.Application.Customers.Commands.CreateCustomer;
using BaseTemplate.Application.Customers.Commands.UpdateCustomer;
using BaseTemplate.Application.Customers.Commands.DeleteCustomer;
using BaseTemplate.Application.Customers.Queries.GetCustomerById;
using BaseTemplate.Application.Customers.Queries.GetCustomers;
using BaseTemplate.Application.Addresses.Commands.CreateAddress;
using BaseTemplate.Application.Addresses.Commands.UpdateAddress;
using BaseTemplate.Application.Addresses.Commands.DeleteAddress;
using BaseTemplate.Application.Addresses.Queries.GetAddressesByCustomer;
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

        // Users
        services.AddScoped<GetUsersQueryHandler>();
        services.AddScoped<GetUserByIdQueryHandler>();
        services.AddScoped<CreateUserCommandHandler>();
        services.AddScoped<UpdateUserCommandHandler>();
        services.AddScoped<DeleteUserCommandHandler>();
        services.AddScoped<SetUserStatusCommandHandler>();
        services.AddScoped<ResetPasswordCommandHandler>();

        // Settings
        services.AddScoped<GetSettingsQueryHandler>();
        services.AddScoped<GetSettingByKeyQueryHandler>();
        services.AddScoped<CreateSettingCommandHandler>();
        services.AddScoped<UpdateSettingCommandHandler>();
        services.AddScoped<DeleteSettingCommandHandler>();

        // Files
        services.AddScoped<UploadFileCommandHandler>();
        services.AddScoped<GetFileQueryHandler>();
        services.AddScoped<DeleteFileCommandHandler>();

        // Audit
        services.AddScoped<GetAuditLogsQueryHandler>();

        // Customers
        services.AddScoped<CreateCustomerCommandHandler>();
        services.AddScoped<UpdateCustomerCommandHandler>();
        services.AddScoped<DeleteCustomerCommandHandler>();
        services.AddScoped<GetCustomerByIdQueryHandler>();
        services.AddScoped<GetCustomersQueryHandler>();

        // Addresses
        services.AddScoped<CreateAddressCommandHandler>();
        services.AddScoped<UpdateAddressCommandHandler>();
        services.AddScoped<DeleteAddressCommandHandler>();
        services.AddScoped<GetAddressesByCustomerQueryHandler>();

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
