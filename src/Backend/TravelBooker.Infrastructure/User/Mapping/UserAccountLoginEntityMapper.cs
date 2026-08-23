using Riok.Mapperly.Abstractions;
using TravelBooker.Application.Common.Contracts.Mapping;
using TravelBooker.Domain;
using TravelBooker.Domain.User;
using TravelBooker.Infrastructure.Entities;

namespace TravelBooker.Infrastructure.User.Mapping
{
    [Mapper]
    public partial class UserAccountLoginEntityMapper : IBaseEntityMapper<UserAccountLogin, UserAccountLoginEntity>
    {
        [UseMapper] private readonly UserAccountTokenEntityMapper _tokenMapper = new();

        public partial UserAccountLogin ToDomain(UserAccountLoginEntity entity);

        // Used right after CreateAndSaveAsync inserts a login: any UserAccountLoginRoles just attached to the
        // graph only have their FK set (not the pre-existing UserAccountRole navigation), so walking into
        // MapLoginRole -> MapRole would dereference a null nav. Skip both child collections entirely here.
        [MapperIgnoreTarget(nameof(UserAccountLogin.UserAccountLoginRoles))]
        [MapperIgnoreTarget(nameof(UserAccountLogin.UserAccountTokens))]
        public partial UserAccountLogin ToDomainAfterInsert(UserAccountLoginEntity entity);

        [MapperIgnoreTarget(nameof(UserAccountLoginEntity.UserAccountTokens))]
        [MapperIgnoreSource(nameof(UserAccountLogin.UserAccountTokens))]
        [MapperIgnoreTarget(nameof(UserAccountLoginEntity.UserAccountLoginRoles))]
        [MapperIgnoreSource(nameof(UserAccountLogin.UserAccountLoginRoles))]
        public partial UserAccountLoginEntity ToEntity(UserAccountLogin domainModel);

        [MapperIgnoreSource(nameof(UserAccountLoginRoleEntity.UserAccountLogin))]
        [MapperIgnoreTarget(nameof(UserAccountLoginRole.UserAccountLogin))]
        private partial UserAccountLoginRole MapLoginRole(UserAccountLoginRoleEntity entity);

        [MapperIgnoreSource(nameof(UserAccountRoleEntity.UserAccountLoginRoles))]
        [MapperIgnoreTarget(nameof(UserAccountRole.UserAccountLoginRoles))]
        private partial UserAccountRole MapRole(UserAccountRoleEntity entity);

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
