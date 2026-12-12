using TravelBooker.Domain.Common;

namespace TravelBooker.Domain.User
{
    public class UserAccountToken : BaseDomainModel
    {
        public string? Token { get; set; }

        public long UserAccountLoginId { get; set; }

        public UserAccountTokenType TokenType { get; set; }

        public DateTime? ExpiryDate { get; set; }
    }
}
