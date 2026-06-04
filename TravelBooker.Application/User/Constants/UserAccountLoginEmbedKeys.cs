using TravelBooker.Domain;
using TravelBooker.Domain.User;

namespace TravelBooker.Application.User.Constants
{
    public static class UserAccountLoginEmbedKeys
    {

        private const string LoginRoles = nameof(UserAccountLogin.UserAccountLoginRoles);

        public const string Tokens = nameof(UserAccountLogin.UserAccountTokens);

        public const string LoginRolesWithRole = $"{LoginRoles}.{nameof(UserAccountLoginRole.UserAccountRole)}";
    }
}
