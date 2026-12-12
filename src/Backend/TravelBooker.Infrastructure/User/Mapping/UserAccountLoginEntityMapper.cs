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

        public partial UserAccountLogin ToDomain(UserAccountLoginEntity entity);

        // Used right after CreateAndSaveAsync inserts a login: any UserAccountLoginRoles just attached to the
        // graph only have their FK set (not the pre-existing UserAccountRole navigation), so walking into
        // MapLoginRole -> MapRole would dereference a null nav. Skip both child collections entirely here.
        [MapperIgnoreSource(nameof(UserAccountLoginEntity.UserAccountLoginRoles))]
        [MapperIgnoreTarget(nameof(UserAccountLogin.UserAccountLoginRoles))]
        public partial UserAccountLogin ToDomainAfterInsert(UserAccountLoginEntity entity);

        [MapperIgnoreTarget(nameof(UserAccountLoginEntity.UserAccountLoginRoles))]
        [MapperIgnoreSource(nameof(UserAccountLogin.UserAccountLoginRoles))]
        public partial UserAccountLoginEntity ToEntity(UserAccountLogin domainModel);

        [MapperIgnoreSource(nameof(UserAccountLoginRoleEntity.UserAccountLogin))]
        [MapperIgnoreTarget(nameof(UserAccountLoginRole.UserAccountLogin))]
        private partial UserAccountLoginRole MapLoginRole(UserAccountLoginRoleEntity entity);

    }
}
