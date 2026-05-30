using Riok.Mapperly.Abstractions;
using TravelBooker.Application.Common.Contracts.Mapping;
using TravelBooker.Domain;
using TravelBooker.Infrastructure.Entities;

namespace TravelBooker.Infrastructure.User.Mapping
{
    [Mapper]
    public partial class UserAccountLoginEntityMapper : IBaseEntityMapper<UserAccountLogin, UserAccountLoginEntity>
    {
        [MapperIgnoreSource(nameof(UserAccountLoginEntity.UserAccountTokens))]
        public partial UserAccountLogin ToDomain(UserAccountLoginEntity entity);

        [MapperIgnoreTarget(nameof(UserAccountLoginEntity.UserAccountTokens))]
        public partial UserAccountLoginEntity ToEntity(UserAccountLogin domainModel);
    }
}
