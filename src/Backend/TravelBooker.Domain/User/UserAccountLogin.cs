using TravelBooker.Domain.User;

namespace TravelBooker.Domain
{
    public class UserAccountLogin
    {
        public long Id { get; set; }
        public required string Email { get; set; }

        public required string Password { get; set; }

        public DateTime DateCreated { get; set; }
        public DateTime DateUpdated { get; set; }

        public bool IsVerified { get; set; }

        public bool IsDeactivationNotificationSent { get; set; }

        public virtual IEnumerable<UserAccountLoginRole>? UserAccountLoginRoles { get; set; }

        public virtual IEnumerable<UserAccountToken>? UserAccountTokens { get; set; }
    }
}
