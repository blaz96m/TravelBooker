using Riok.Mapperly.Abstractions;
using TravelBooker.Application.Common.Contracts.Mapping;
using TravelBooker.Domain.User;
using TravelBooker.Infrastructure.Entities;

namespace TravelBooker.Infrastructure.User.Mapping
{
    [Mapper]
    public partial class UserAccountTokenEntityMapper : IBaseEntityMapper<UserAccountToken, UserAccountTokenEntity>
    {
        [MapperIgnoreSource(nameof(UserAccountTokenEntity.UserAccountLogin))]
        public partial UserAccountToken ToDomain(UserAccountTokenEntity entity);

        [MapperIgnoreTarget(nameof(UserAccountTokenEntity.UserAccountLogin))]
        public partial UserAccountTokenEntity ToEntity(UserAccountToken domainModel);

        [UserMapping]
        private static int MapTokenType(UserAccountTokenType tokenType) => (int)tokenType;

        [UserMapping]
        private static UserAccountTokenType MapTokenType(int tokenType) => (UserAccountTokenType)tokenType;


    }
}
