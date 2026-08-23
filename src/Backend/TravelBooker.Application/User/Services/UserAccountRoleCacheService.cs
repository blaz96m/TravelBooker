using Microsoft.Extensions.Caching.Distributed;
using TravelBooker.Application.Common.Constants;
using TravelBooker.Application.Common.Models.Request;
using TravelBooker.Application.Common.Services;
using TravelBooker.Application.User.Contracts.Repositories;
using TravelBooker.Application.User.Contracts.Services;
using TravelBooker.Domain.User;

namespace TravelBooker.Application.User.Services
{
    public class UserAccountRoleCacheService(IDistributedCache cache, IUserAccountRoleRepository repository)
    : BaseCacheService<UserAccountRole>(cache, CacheSectionKeys.UserAccountRoles),
      IUserAccountRoleCacheService
    {

        public async Task<UserAccountRole[]> GetAllUserAccountRoles(CancellationToken cancellationToken = default)
        {
            var fallback = () => repository.GetAllAsync(new RequestModel(), cancellationToken: cancellationToken);
            var roles = await GetAllItemsAsync(fallback, cancellationToken: cancellationToken);
            return roles.ToArray();
        }
        public async Task<UserAccountRole?> GetRoleByName(string roleName, CancellationToken cancellationToken = default)
        {
            var userAcountRoles = await GetAllUserAccountRoles(cancellationToken);
            return userAcountRoles.Where(x => x.Name == roleName).FirstOrDefault();
        }

        public async Task<UserAccountRole?> GetRoleById(long roleId, CancellationToken cancellationToken)
        {
            var userAccountRoles = await GetAllUserAccountRoles(cancellationToken);
            return userAccountRoles.Where(x => x.Id == roleId).FirstOrDefault();
        }

    }
}
