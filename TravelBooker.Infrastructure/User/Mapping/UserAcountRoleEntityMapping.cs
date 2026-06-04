using Riok.Mapperly.Abstractions;
using TravelBooker.Domain;
using TravelBooker.Domain.User;
using TravelBooker.Infrastructure.Entities;

namespace TravelBooker.Infrastructure.User.Mapping
{
    [Mapper]
    public partial class UserAcountRoleEntityMapping
    {
        public partial UserAccountRole ToDomain(UserAccountRoleEntity entity);

        [MapperIgnoreTarget(nameof(UserAccountRoleEntity.UserAccountRolePermissionSections))]
        [MapperIgnoreTarget(nameof(UserAccountRoleEntity.UserAccountLoginRoles))]
        [MapperIgnoreSource(nameof(UserAccountRole.UserAccountRolePermissionSections))]
        [MapperIgnoreSource(nameof(UserAccountRole.UserAccountLoginRoles))]
        public partial UserAccountRoleEntity ToEntity(UserAccountRole domain);

        [MapperIgnoreSource(nameof(UserAccountLoginRoleEntity.UserAccountLogin))]
        [MapperIgnoreSource(nameof(UserAccountLoginRoleEntity.UserAccountRole))]
        [MapperIgnoreTarget(nameof(UserAccountLoginRole.UserAccountLogin))]
        [MapperIgnoreTarget(nameof(UserAccountLoginRole.UserAccountRole))]
        private partial UserAccountLoginRole MapLoginRole(UserAccountLoginRoleEntity entity);

        [MapperIgnoreTarget(nameof(UserAccountLoginEntity.UserAccountLoginRoles))]
        [MapperIgnoreTarget(nameof(UserAccountLoginEntity.UserAccountTokens))]
        [MapperIgnoreSource(nameof(UserAccountLoginEntity.UserAccountLoginRoles))]
        [MapperIgnoreSource(nameof(UserAccountLoginEntity.UserAccountTokens))]
        private partial UserAccountLogin MapUserLogin(UserAccountLoginEntity entity);

        [MapperIgnoreSource(nameof(UserAccountRolePermissionSectionEntity.UserAccountRole))]
        [MapperIgnoreTarget(nameof(UserAccountRolePermissionSection.UserAccountRole))]
        private partial UserAccountRolePermissionSection MapPermissionSection(UserAccountRolePermissionSectionEntity entity);

        [MapperIgnoreSource(nameof(AppSectionEntity.UserAccountRolePermissionSections))]
        [MapperIgnoreTarget(nameof(AppSection.UserAccountRolePermissionSections))]
        private partial AppSection MapAppSection(AppSectionEntity entity);

        [MapperIgnoreSource(nameof(UserAccountPermissionEntity.UserAccountRolePermissionSections))]
        [MapperIgnoreTarget(nameof(UserAccountPermission.UserAccountRolePermissionSections))]
        private partial UserAccountPermission MapPermission(UserAccountPermissionEntity entity);
    }
}
