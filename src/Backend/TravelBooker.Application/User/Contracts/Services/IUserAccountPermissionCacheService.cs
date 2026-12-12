using TravelBooker.Application.Common.Contracts.Services;
using TravelBooker.Domain.User;

namespace TravelBooker.Application.User.Contracts.Services
{
    public interface IUserAccountPermissionCacheService : IBaseLookupCacheService<UserAccountPermission>;
}
