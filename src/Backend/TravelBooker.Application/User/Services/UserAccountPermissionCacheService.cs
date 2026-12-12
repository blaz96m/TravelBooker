using Microsoft.Extensions.Caching.Distributed;
using TravelBooker.Application.Common.Constants;
using TravelBooker.Application.Common.Services;
using TravelBooker.Application.User.Contracts.Repositories;
using TravelBooker.Application.User.Contracts.Services;
using TravelBooker.Domain.User;

namespace TravelBooker.Application.User.Services
{
    public class UserAccountPermissionCacheService(
    IDistributedCache cacheService, IUserAccountPermissionRepository repository
    ) :
    BaseLookupCacheService<UserAccountPermission>(
    cacheService, CacheSectionKeys.UserAccountPermissions, repository
    ), IUserAccountPermissionCacheService;
}
