namespace TravelBooker.Domain.User
{
    public class UserAccountToken
    {
        public long Id { get; set; }

        public UserAccountTokenType UserTokenType { get; set; }

        public DateTime DateCreated { get; set; }

        public DateTime DateUpdated { get; set; }

        public DateTime ExpiryDate { get; set; }
    }
}
