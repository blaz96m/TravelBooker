using TravelBooker.Application.App.Contracts.Repositories;
using TravelBooker.Application.User.Contracts.Repositories;
using TravelBooker.Infrastructure.App.Repositories;
using TravelBooker.Infrastructure.User.Repositories;

namespace TravelBooker.Api.Utils
{
    public static class RepositoryRegistrationHandler
    {
        public static void RegisterRepositories(this IServiceCollection services)
        {
            RegisterAppRepositories(services);
            RegisterUserRepositories(services);
        }

        private static void RegisterAppRepositories(IServiceCollection services)
        {
            services.AddScoped<IAppSectionRepository, AppSectionRepository>();
        }

        private static void RegisterUserRepositories(IServiceCollection services)
        {
            services.AddScoped<IUserAccountRoleRepository, UserAccountRoleRepository>();
            services.AddScoped<IUserAccountPermissionRepository, UserAccountPermissionRepository>();
            services.AddScoped<IUserAccountRolePermissionSectionRepository, UserAccountRolePermissionSectionRepository>();
            services.AddScoped<IUserAccountLoginRepository, UserAccountLoginRepository>();
            services.AddScoped<IUserAccountTokenRepository, UserAccountTokenRepository>();

        }
    }
}
