using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;

namespace BaseTemplate.Api.Authorization;

public sealed class PermissionAuthorizationPolicyProvider : DefaultAuthorizationPolicyProvider
{
    public PermissionAuthorizationPolicyProvider(IOptions<AuthorizationOptions> options)
        : base(options) { }

    public override async Task<AuthorizationPolicy?> GetPolicyAsync(string policyName)
    {
        // Check built-in policies first
        var policy = await base.GetPolicyAsync(policyName);
        if (policy is not null)
            return policy;

        // Treat any unknown policy name as a permission code (e.g. "users.create")
        return new AuthorizationPolicyBuilder()
            .RequireAuthenticatedUser()
            .AddRequirements(new PermissionRequirement(policyName))
            .Build();
    }
}
