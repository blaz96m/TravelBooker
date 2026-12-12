using Riok.Mapperly.Abstractions;
using TravelBooker.Application.User.Dto;
using TravelBooker.Domain;

namespace TravelBooker.Application.User.Mapping
{
    [Mapper]
    public static partial class UserAccountLoginDomainMapper
    {
        [MapperIgnoreTarget(nameof(UserAccountLogin.Id))]
        [MapperIgnoreTarget(nameof(UserAccountLogin.DateCreated))]
        [MapperIgnoreTarget(nameof(UserAccountLogin.DateUpdated))]
        [MapperIgnoreTarget(nameof(UserAccountLogin.IsVerified))]
        [MapperIgnoreTarget(nameof(UserAccountLogin.IsDeactivationNotificationSent))]
        [MapperIgnoreTarget(nameof(UserAccountLogin.UserAccountLoginRoles))]
        public static partial UserAccountLogin ToDomain(UserAccountLoginDto UserAccountLoginCreateDto);

        [MapperIgnoreTarget(nameof(UserAccountLogin.Id))]
        [MapperIgnoreTarget(nameof(UserAccountLogin.DateCreated))]
        [MapperIgnoreTarget(nameof(UserAccountLogin.DateUpdated))]
        [MapperIgnoreTarget(nameof(UserAccountLogin.IsVerified))]
        [MapperIgnoreTarget(nameof(UserAccountLogin.IsDeactivationNotificationSent))]
        [MapperIgnoreTarget(nameof(UserAccountLogin.UserAccountLoginRoles))]
        [MapperIgnoreSource(nameof(UserAccountRegisterDto.UserAccountRoleId))]
        public static partial UserAccountLogin ToDomain(UserAccountRegisterDto UserAccountLoginCreateDto);

    }

}
