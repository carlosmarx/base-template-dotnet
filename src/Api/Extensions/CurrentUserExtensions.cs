using System.Security.Claims;
using BaseTemplate.Application.Common.Interfaces;

namespace BaseTemplate.Api.Extensions;

internal sealed class CurrentUser : ICurrentUser
{
    private readonly IHttpContextAccessor _accessor;
    private ClaimsPrincipal? User => _accessor.HttpContext?.User;

    public CurrentUser(IHttpContextAccessor accessor) => _accessor = accessor;

    public Guid? Id => Guid.TryParse(User?.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? User?.FindFirstValue("sub"), out var id) ? id : null;

    public string? Email => User?.FindFirstValue(ClaimTypes.Email)
        ?? User?.FindFirstValue("email");

    public bool IsAuthenticated => User?.Identity?.IsAuthenticated ?? false;

    public IEnumerable<string> Roles =>
        User?.FindAll(ClaimTypes.Role).Select(c => c.Value) ?? [];

    public IEnumerable<string> Permissions =>
        User?.FindAll("permission").Select(c => c.Value) ?? [];

    public bool HasPermission(string permission) =>
        Permissions.Contains(permission);
}

public static class CurrentUserExtensions
{
    public static IServiceCollection AddCurrentUser(this IServiceCollection services)
    {
        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUser, CurrentUser>();
        return services;
    }
}
