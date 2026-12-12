using Riok.Mapperly.Abstractions;
using TravelBooker.Application.Common.Contracts.Mapping;
using TravelBooker.Domain.User;
using TravelBooker.Infrastructure.Entities;

namespace TravelBooker.Infrastructure.User.Mapping
{
    [Mapper]
    public partial class UserAccountRolePermissionSectionEntityMapper : IBaseEntityMapper<UserAccountRolePermissionSection, UserAccountRolePermissionSectionEntity>
    {
        [MapperIgnoreSource(nameof(UserAccountRolePermissionSectionEntity.AppSection))]
        [MapperIgnoreSource(nameof(UserAccountRolePermissionSectionEntity.UserAccountPermission))]
        [MapperIgnoreSource(nameof(UserAccountRolePermissionSectionEntity.UserAccountRole))]
        public partial UserAccountRolePermissionSection ToDomain(UserAccountRolePermissionSectionEntity entity);

        [MapperIgnoreTarget(nameof(UserAccountRolePermissionSectionEntity.AppSection))]
        [MapperIgnoreTarget(nameof(UserAccountRolePermissionSectionEntity.UserAccountPermission))]
        [MapperIgnoreTarget(nameof(UserAccountRolePermissionSectionEntity.UserAccountRole))]
        public partial UserAccountRolePermissionSectionEntity ToEntity(UserAccountRolePermissionSection domainModel);

    }
}
