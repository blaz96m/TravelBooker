using Microsoft.Extensions.Caching.Distributed;
using TravelBooker.Application.Common.Constants;
using TravelBooker.Application.Common.Services;
using TravelBooker.Application.User.Contracts.Repositories;
using TravelBooker.Application.User.Contracts.Services;
using TravelBooker.Domain.User;

namespace TravelBooker.Application.User.Services
{
    public class UserAccountRolePermissionSectionCacheService(IDistributedCache cache, IUserAccountRolePermissionSectionRepository repository)
        : BaseCacheService<UserAccountRolePermissionSection>(cache, CacheSectionKeys.UserAccountPermissionSectionsByRole),
          IUserAccountRolePermissionSectionCacheService
    {
        public async Task<Dictionary<long, List<UserAccountRolePermissionSection>>> GetPermissionSectionsByRoleAsync(CancellationToken cancellationToken = default)
        {
            var sections = await GetAllItemsAsync(() => repository.GetAllAsync(cancellationToken), cancellationToken: cancellationToken);
            return (sections).GroupBy(x => x.UserAccountRoleId).ToDictionary(g => g.Key, g => g.ToList());
        }
    }
}
