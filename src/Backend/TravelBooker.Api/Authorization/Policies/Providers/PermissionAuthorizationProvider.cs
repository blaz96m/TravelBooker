using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;
using TravelBooker.Api.Authorization.Policies.Attributes;
using TravelBooker.Api.Authorization.Policies.Requirements;

namespace TravelBooker.Api.Authorization.Policies.Providers
{
    public class PermissionAuthorizationPolicyProvider(IOptions<AuthorizationOptions> options) : IAuthorizationPolicyProvider
    {
        private const string PolicyPrefix = "PermmisionAuthorization";

        private DefaultAuthorizationPolicyProvider DefaultPolicyProvider { get; } = new(options);

        public Task<AuthorizationPolicy> GetDefaultPolicyAsync() => DefaultPolicyProvider.GetDefaultPolicyAsync();

        public Task<AuthorizationPolicy?> GetFallbackPolicyAsync() => DefaultPolicyProvider.GetFallbackPolicyAsync();

        public Task<AuthorizationPolicy?> GetPolicyAsync(string policyName)
        {

            if (!policyName.StartsWith(PolicyPrefix))
            {
                return DefaultPolicyProvider.GetPolicyAsync(policyName);
            }

            var (appSection, permissionOperator, permissions) = PermissionAuthorizationAttribute.DeconstructPolicyArguments(policyName);

            var requirement = new PermissionAuthorizationRequirement(appSection, permissionOperator, permissions);

            var policy = new AuthorizationPolicyBuilder();
            policy.AddRequirements(requirement);

            return Task.FromResult<AuthorizationPolicy?>(policy.Build());

        }
    }
}
