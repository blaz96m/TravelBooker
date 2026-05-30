using TravelBooker.Domain.User;

namespace TravelBooker.Application.User.Dto
{
    public class UserAccountTokenCreateDto
    {
        public required string TokenSectionName { get; set; }
        public long UserAccountLoginId { get; set; }

        public UserAccountTokenType TokenType { get; set; }

        public DateTime? ExpiryDate { get; set; }

        public string[] AdditionalTokenPayload = [];
    }
}
