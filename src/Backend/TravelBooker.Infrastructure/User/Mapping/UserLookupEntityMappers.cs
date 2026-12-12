using Riok.Mapperly.Abstractions;
using TravelBooker.Application.Common.Contracts.Mapping;
using TravelBooker.Domain.User;
using TravelBooker.Infrastructure.Entities;

namespace TravelBooker.Infrastructure.User.Mapping
{

    [Mapper]
    public partial class UserAccountRoleEntityMappper :
          IBaseEntityMapper<UserAccountRole, UserAccountRoleEntity>
    {
        public partial UserAccountRole ToDomain(UserAccountRoleEntity entity);

        public partial UserAccountRoleEntity ToEntity(UserAccountRole domain);
    }

    [Mapper]
    public partial class UserAccountPermissionEntityMapper :
          IBaseEntityMapper<UserAccountPermission, UserAccountPermissionEntity>
    {
        public partial UserAccountPermission ToDomain(UserAccountPermissionEntity entity);

        public partial UserAccountPermissionEntity ToEntity(UserAccountPermission domain);
    }
}
