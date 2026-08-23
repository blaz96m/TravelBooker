using TravelBooker.Application.Common.Contracts.Mapping;
using TravelBooker.Application.User.Contracts.Repositories;
using TravelBooker.Application.User.Filters;
using TravelBooker.Domain.User;
using TravelBooker.Infrastructure.Common.Repositories;
using TravelBooker.Infrastructure.Context;
using TravelBooker.Infrastructure.Entities;

namespace TravelBooker.Infrastructure.User.Repositories
{
    public class UserAccountRoleRepository
        (
        AppDbContext context,
        IBaseEntityMapper<UserAccountRole, UserAccountRoleEntity> mapper
        ) :
        BaseRepository<UserAccountRoleEntity, UserAccountRole, UserAccountRoleFilter>(context, mapper),
        IUserAccountRoleRepository
    {
        protected override string[] AllowedEmbeds { get; } = [];

        protected override IQueryable<UserAccountRoleEntity> ApplyFilter(UserAccountRoleFilter filter, IQueryable<UserAccountRoleEntity> query)
        {
            if (!String.IsNullOrWhiteSpace(filter.Name))
            {
                query = query.Where(x => x.Name.Contains(filter.Name));
            }
            return query;
        }
    }
}
