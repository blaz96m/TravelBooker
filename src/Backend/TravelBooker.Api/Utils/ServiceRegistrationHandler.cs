using TravelBooker.Application.App.Contracts.Services;
using TravelBooker.Application.App.Services;
using TravelBooker.Application.Common.Contracts.Persistence;
using TravelBooker.Application.Common.Contracts.Services;
using TravelBooker.Application.Logging.Services;
using TravelBooker.Application.User.Contracts.Facades;
using TravelBooker.Application.User.Contracts.Services;
using TravelBooker.Application.User.Facades;
using TravelBooker.Application.User.Services;
using TravelBooker.Infrastructure.Common.Services;

namespace TravelBooker.Api.Utils
{
    public static class ServiceRegistrationHandler
    {
        public static void RegisterServices(this IServiceCollection services)
        {
            RegisterCoreServices(services);
            RegisterAppServices(services);
            RegisterUserServices(services);
        }

        private static void RegisterCoreServices(IServiceCollection services)
        {
            services.AddSingleton<ILoggerService, LoggerService>();
            services.AddScoped<IEmailService, EmailService>();
        }

        private static void RegisterAppServices(IServiceCollection services)
        {
            services.AddScoped<IAppSectionCacheService, AppSectionCacheService>();
        }

        private static void RegisterUserServices(IServiceCollection services)
        {
            services.AddScoped<IUserAccountRoleCacheService, UserAccountRoleCacheService>();
            services.AddScoped<IUserAccountPermissionCacheService, UserAccountPermissionCacheService>();
            services.AddScoped<IUserAccountRolePermissionSectionCacheService, UserAccountRolePermissionSectionCacheService>();
            services.AddScoped<IUserAuthenticationServiceFacade, UserAuthenticationServiceFacade>();
            services.AddScoped<IUserAuthenticationService, UserAuthenticationService>();
            services.AddScoped<IUserAccountTokenService, UserAccountTokenService>();
        }
    }
}
