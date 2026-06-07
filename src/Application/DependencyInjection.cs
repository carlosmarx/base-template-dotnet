using System.Reflection;
using BaseTemplate.Application.Auth.Commands.Login;
using BaseTemplate.Application.Auth.Commands.Logout;
using BaseTemplate.Application.Auth.Commands.Refresh;
using BaseTemplate.Application.Auth.Commands.Revoke;
using BaseTemplate.Application.Auth.Queries.GetCurrentUser;
using BaseTemplate.Application.Common.Settings;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace BaseTemplate.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

        services.AddScoped<LoginCommandHandler>();
        services.AddScoped<LogoutCommandHandler>();
        services.AddScoped<RefreshTokenCommandHandler>();
        services.AddScoped<RevokeTokenCommandHandler>();
        services.AddScoped<GetCurrentUserQueryHandler>();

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
