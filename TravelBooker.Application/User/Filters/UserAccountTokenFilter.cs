using TravelBooker.Application.Common.Models.Request;
using TravelBooker.Domain.User;

namespace TravelBooker.Application.User.Filters
{
    public class UserAccountTokenFilter : BaseFilter
    {
        public long? UserAccountLoginId { get; set; }

        public UserAccountTokenType? TokenType { get; set; }

        public string Token { get; set; } = String.Empty;
    }
}
