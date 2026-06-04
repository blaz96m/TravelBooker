using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;
using TravelBooker.Application.User.Contracts.Services;
using TravelBooker.Domain.User;
using TravelBooker.Infrastructure.Context;
using TravelBooker.Infrastructure.Entities;

namespace TravelBooker.Infrastructure.User.Services
{
    public class UserAccountRolePermissionSectionCacheService
        (
        AppDbContext context,
        IDistributedCache cacheService
        ) : IUserAccountRolePermissionSectionCacheService
    {

        private async Task<Dictionary<long, List<UserAccountRolePermissionSection>>> FetchAndGroupData(CancellationToken cancellationToken = default)
        {
            var rolePermissionSections = context.UserAccountRolePermissionSections;
            var entities = await rolePermissionSections
                .Include(x => x.AppSection)
                .Include(x => x.UserAccountRole)
                .AsNoTracking()
                .ToListAsync(cancellationToken);

            return entities.GroupBy(x => x.UserAccountRoleId).ToDictionary(g => g.Key, g => g.Select(MapToDomain).ToList());
        }

        private static UserAccountRolePermissionSection MapToDomain(UserAccountRolePermissionSectionEntity entity)
        {
            return new()
            {
                UserAccountRoleId = entity.UserAccountRoleId,
                UserAccountPermissionId = entity.UserAccountPermissionId,
                AppSectionId = entity.AppSectionId,
                DateCreated = entity.DateCreated,
                AppSection = entity.AppSection is null ? null : new AppSection
                {
                    Id = entity.AppSection.Id,
                    Name = entity.AppSection.Name,
                    DateCreated = entity.AppSection.DateCreated,
                    DateUpdated = entity.AppSection.DateUpdated,
                },
                UserAccountPermission = entity.UserAccountPermission is null ? null : new UserAccountPermission
                {
                    Id = entity.UserAccountPermission.Id,
                    Name = entity.UserAccountPermission.Name,
                    Description = entity.UserAccountPermission.Description,
                    DateCreated = entity.UserAccountPermission.DateCreated,
                    DateUpdated = entity.UserAccountPermission.DateUpdated,
                }
            };
        }


        private const string CacheKey = "RolePermissionSection:All";
        public async Task<Dictionary<long, List<UserAccountRolePermissionSection>>> GetPermissionSectionsByRoleAsync(CancellationToken cancellationToken = default)
        {
            var cachedPermissionSectionsGroupedByRole = await cacheService.GetAsync(CacheKey, cancellationToken);
            if (cachedPermissionSectionsGroupedByRole != null)
            {
                return JsonSerializer.Deserialize<Dictionary<long, List<UserAccountRolePermissionSection>>>(cachedPermissionSectionsGroupedByRole)!;
            }

            var permissionSectionsGroupedByRole = await FetchAndGroupData(cancellationToken);
            await cacheService.SetStringAsync(CacheKey, JsonSerializer.Serialize(permissionSectionsGroupedByRole), cancellationToken);

            return permissionSectionsGroupedByRole;
        }

        public async Task InvalidateAsync(CancellationToken cancellationToken = default) => await cacheService.RemoveAsync(CacheKey, cancellationToken);
    }
}
