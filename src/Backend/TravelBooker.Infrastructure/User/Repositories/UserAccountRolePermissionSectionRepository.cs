using Microsoft.EntityFrameworkCore;
using TravelBooker.Application.Common.Contracts.Mapping;
using TravelBooker.Application.User.Contracts.Repositories;
using TravelBooker.Domain.User;
using TravelBooker.Infrastructure.Common.Extensions;
using TravelBooker.Infrastructure.Context;
using TravelBooker.Infrastructure.Entities;

namespace TravelBooker.Infrastructure.User.Repositories
{
    public class UserAccountRolePermissionSectionRepository(
        AppDbContext context,
        IBaseEntityMapper<UserAccountRolePermissionSection, UserAccountRolePermissionSectionEntity> mapper
        ) : IUserAccountRolePermissionSectionRepository
    {
        public async Task<IEnumerable<UserAccountRolePermissionSection>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var entities = await context.UserAccountRolePermissionSections
                .Include(x => x.AppSection)
                .Include(x => x.UserAccountPermission)
                .AsNoTracking()
                .ToListAsync(cancellationToken);

            return mapper.ToDomain(entities);
        }
    }
}
