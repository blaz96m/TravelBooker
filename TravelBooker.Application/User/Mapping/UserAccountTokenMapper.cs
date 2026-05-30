using Riok.Mapperly.Abstractions;
using TravelBooker.Application.User.Dto;
using TravelBooker.Domain.User;

namespace TravelBooker.Application.User.Mapping
{
    [Mapper]
    public static partial class UserAccountTokenMapper
    {
        [MapperIgnoreSource(nameof(UserAccountTokenCreateDto.TokenSectionName))]
        [MapperIgnoreSource(nameof(UserAccountTokenCreateDto.AdditionalTokenPayload))]
        [MapperIgnoreTarget(nameof(UserAccountToken.Id))]
        [MapperIgnoreTarget(nameof(UserAccountToken.DateCreated))]
        [MapperIgnoreTarget(nameof(UserAccountToken.DateUpdated))]
        [MapperIgnoreTarget(nameof(UserAccountToken.Token))]

        public static partial UserAccountToken ToDomain(UserAccountTokenCreateDto dto);
    }
}
