using TravelBooker.Domain.Common;

namespace TravelBooker.Domain.User
{
    public class UserRefreshToken : BaseDomainModel
    {
        public long UserSessionId { get; set; }

        public required string TokenHash { get; set; }

        public DateTime ExpiresAt { get; set; }

        public DateTime LastActivityAt { get; set; }

        public virtual UserSession UserSession { get; set; } = null!;
    }
}
