using Riok.Mapperly.Abstractions;
using TravelBooker.Application.Common.Contracts.Mapping;
using TravelBooker.Domain;
using TravelBooker.Infrastructure.Entities;

namespace TravelBooker.Infrastructure.User.Mapping
{
    [Mapper]
    public partial class UserAccountLoginEntityMapper : IBaseEntityMapper<UserAccountLogin, UserAccountLoginEntity>
    {
        public partial UserAccountLogin ToDomain(UserAccountLoginEntity entity);

        public partial UserAccountLoginEntity ToEntity(UserAccountLogin domainModel);
    }
}
