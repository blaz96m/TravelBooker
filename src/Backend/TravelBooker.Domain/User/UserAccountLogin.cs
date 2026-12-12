using TravelBooker.Domain.Common;
using TravelBooker.Domain.User;

namespace TravelBooker.Domain
{
    public class UserAccountLogin : BaseDomainModel
    {
        public required string Email { get; set; }

        public required string Password { get; set; }

        public bool IsVerified { get; set; }

        public bool IsDeactivationNotificationSent { get; set; }

        public virtual IEnumerable<UserAccountLoginRole> UserAccountLoginRoles { get; set; } = new List<UserAccountLoginRole>();


    }
}
