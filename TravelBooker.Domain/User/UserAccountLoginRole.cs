namespace TravelBooker.Domain.User
{
    public class UserAccountLoginRole
    {
        public long UserAccountLoginId { get; set; }
        public long UserAccountRoleId { get; set; }
        public DateTime DateCreated { get; set; }

        public UserAccountLogin? UserAccountLogin { get; set; }

        public UserAccountRole? UserAccountRole { get; set; }
    }
}
