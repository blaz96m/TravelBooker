using TravelBooker.Domain.User;

namespace TravelBooker.Application.User.Contracts.Repositories
{
    public interface IUserAccountRolePermissionSectionRepository
    {
        Task<IEnumerable<UserAccountRolePermissionSection>> GetAllAsync(CancellationToken cancellationToken = default);
    }
}
