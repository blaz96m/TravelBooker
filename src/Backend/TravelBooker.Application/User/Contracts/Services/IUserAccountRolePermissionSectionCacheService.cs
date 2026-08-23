using TravelBooker.Application.Common.Contracts.Services;
using TravelBooker.Domain.User;

namespace TravelBooker.Application.User.Contracts.Services
{
    public interface IUserAccountRolePermissionSectionCacheService : IBaseCacheService<UserAccountRolePermissionSection>
    {
        Task<Dictionary<long, List<UserAccountRolePermissionSection>>> GetPermissionSectionsByRoleAsync(CancellationToken cancellationToken = default);
    }
}
