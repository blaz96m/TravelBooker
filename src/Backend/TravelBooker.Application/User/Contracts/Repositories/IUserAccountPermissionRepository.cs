using TravelBooker.Application.Common.Contracts.Persistence;
using TravelBooker.Domain.User;

namespace TravelBooker.Application.User.Contracts.Repositories
{
    public interface IUserAccountPermissionRepository : IBaseLookupRepository<UserAccountPermission>;
}
