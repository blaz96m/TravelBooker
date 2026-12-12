using TravelBooker.Application.Common.Contracts.Mapping;
using TravelBooker.Application.User.Contracts.Repositories;
using TravelBooker.Domain.User;
using TravelBooker.Infrastructure.Common.Repositories;
using TravelBooker.Infrastructure.Context;
using TravelBooker.Infrastructure.Entities;

namespace TravelBooker.Infrastructure.User.Repositories
{
    public class UserAccountPermissionRepository(
    AppDbContext context, IBaseEntityMapper<UserAccountPermission, UserAccountPermissionEntity> mapper
    ) :
    BaseLookupRepository<UserAccountPermission, UserAccountPermissionEntity>(context, mapper), IUserAccountPermissionRepository;
}
