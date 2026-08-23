using TravelBooker.Application.Common.Contracts.Services;
using TravelBooker.Domain.User;

namespace TravelBooker.Application.User.Contracts.Services
{
    public interface IUserAccountRoleCacheService : IBaseCacheService<UserAccountRole>
    {
        public Task<UserAccountRole[]> GetAllUserAccountRoles(CancellationToken cancellationToken = default);

        public Task<UserAccountRole?> GetRoleByName(string roleName, CancellationToken cancellationToken = default);


        public Task<UserAccountRole?> GetRoleById(long roleId, CancellationToken cancellationToken);
    }
}
