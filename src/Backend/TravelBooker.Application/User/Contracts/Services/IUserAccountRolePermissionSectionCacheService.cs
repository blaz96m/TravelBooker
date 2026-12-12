using TravelBooker.Application.Common.Contracts.Services;
using TravelBooker.Domain.User;

namespace TravelBooker.Application.User.Contracts.Services
{
    public interface IUserAccountRolePermissionSectionCacheService : IBaseCacheService<UserAccountRolePermissionSection>
    {
        Task<Dictionary<long, Dictionary<long, List<long>>>> GetPermissionIdsByRoleAndSectionIdsAsync(CancellationToken cancellationToken = default);
    }
}
