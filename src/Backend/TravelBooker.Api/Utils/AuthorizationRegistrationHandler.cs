using Microsoft.AspNetCore.Authorization;
using TravelBooker.Api.Authorization.Policies.Handlers;
using TravelBooker.Api.Authorization.Policies.Providers;

namespace TravelBooker.Api.Utils
{
    public static class AuthorizationRegistrationHandler
    {
        public static void RegisterAuthorization(this IServiceCollection services)
        {
            services.AddSingleton<IAuthorizationPolicyProvider, PermissionAuthorizationPolicyProvider>();
            services.AddScoped<IAuthorizationHandler, PermissionAuthorizationHandler>();
        }
    }
}
