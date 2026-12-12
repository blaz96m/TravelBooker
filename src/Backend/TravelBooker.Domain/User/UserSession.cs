using System.Net;
using TravelBooker.Domain.Common;

namespace TravelBooker.Domain.User
{
    public class UserSession : BaseDomainModel
    {
        public IPAddress? Ip { get; set; }

        public string? Device { get; set; }

        public long UserAccountLoginId { get; set; }

        public virtual UserAccountLogin UserAccountLogin { get; set; } = null!;

        public virtual ICollection<UserRefreshToken> UserRefreshTokens { get; set; } = new List<UserRefreshToken>();
    }
}
