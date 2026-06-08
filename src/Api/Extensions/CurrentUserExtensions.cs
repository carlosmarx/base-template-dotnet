using System.Security.Claims;
using BaseTemplate.Api.Middlewares;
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

internal sealed class CorrelationIdAccessor(IHttpContextAccessor accessor) : ICorrelationIdAccessor
{
    public string? CorrelationId =>
        accessor.HttpContext?.Items[CorrelationIdMiddleware.Header] as string;
}

internal sealed class HttpRequestInfo(IHttpContextAccessor accessor) : IHttpRequestInfo
{
    public string? IpAddress =>
        accessor.HttpContext?.Connection.RemoteIpAddress?.ToString();

    public string? UserAgent =>
        accessor.HttpContext?.Request.Headers.UserAgent.FirstOrDefault();
}

public static class CurrentUserExtensions
{
    public static IServiceCollection AddCurrentUser(this IServiceCollection services)
    {
        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUser, CurrentUser>();
        services.AddScoped<ICorrelationIdAccessor, CorrelationIdAccessor>();
        services.AddScoped<IHttpRequestInfo, HttpRequestInfo>();
        return services;
    }
}
