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
        public async Task<Dictionary<long, Dictionary<long, List<long>>>> GetPermissionIdsByRoleAndSectionIdsAsync(CancellationToken cancellationToken = default)
        {
            var cacheKey = GenerateCacheKey(null);
            var cachedResult = await TryGetCacheItemAsync<Dictionary<long, Dictionary<long, List<long>>>>(cacheKey, cancellationToken);
            if (cachedResult is not null && cachedResult.Any())
            {
                return cachedResult;
            }
            var userAccountRolePermissionSections = await repository.GetAllAsync(cancellationToken);

            var sectionPermissionsByRoleId = userAccountRolePermissionSections.GroupBy(x => x.UserAccountRoleId);
            var permissionsBySectionAndRoleIds = sectionPermissionsByRoleId.ToDictionary(
                rg => rg.Key, rg => rg.GroupBy(rg => rg.AppSectionId).ToDictionary(
                    sg => sg.Key,
                    sg => sg.Select(x => x.UserAccountPermissionId).ToList()
                ));
            if (permissionsBySectionAndRoleIds.Any())
            {
                await SetAsync(cacheKey, permissionsBySectionAndRoleIds, cancellationToken);
            }

            return permissionsBySectionAndRoleIds;
        }
    }
}
