namespace TravelBooker.Domain.User
{
    public class UserAccountRolePermissionSection
    {
        public long UserAccountRoleId { get; set; }
        public long UserAccountPermissionId { get; set; }
        public long AppSectionId { get; set; }
        public DateTime DateCreated { get; set; }

        public DateTime DateUpdated { get; set; }
    }
}
