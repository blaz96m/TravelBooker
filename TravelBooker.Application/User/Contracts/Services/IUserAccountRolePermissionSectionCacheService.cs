using TravelBooker.Domain.User;

namespace TravelBooker.Application.User.Contracts.Services
{
    public interface IUserAccountRolePermissionSectionCacheService
    {
        Task<Dictionary<long, List<UserAccountRolePermissionSection>>> GetPermissionSectionsByRoleAsync(CancellationToken cancellationToken = default);

        Task InvalidateAsync(CancellationToken cancellationToken = default);
    }
}
