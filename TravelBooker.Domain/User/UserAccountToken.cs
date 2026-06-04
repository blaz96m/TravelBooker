namespace TravelBooker.Domain.User
{
    public class UserAccountToken
    {
        public long Id { get; set; }

        public string? Token { get; set; }

        public long UserAccountLoginId { get; set; }

        public UserAccountTokenType TokenType { get; set; }

        public DateTime DateCreated { get; set; }

        public DateTime DateUpdated { get; set; }

        public DateTime? ExpiryDate { get; set; }
    }
}
