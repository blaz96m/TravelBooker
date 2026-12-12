using Riok.Mapperly.Abstractions;
using TravelBooker.Application.Common.Contracts.Mapping;
using TravelBooker.Domain.User;
using TravelBooker.Infrastructure.Entities;

namespace TravelBooker.Infrastructure.User.Mapping
{
    [Mapper]
    public partial class UserSesionEntityMapper : IBaseEntityMapper<UserSession, UserSessionEntity>
    {
        public partial UserSession ToDomain(UserSessionEntity entity);

        public partial UserSessionEntity ToEntity(UserSession domainModel);
    }
}
