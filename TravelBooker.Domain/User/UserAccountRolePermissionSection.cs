namespace TravelBooker.Domain.User
{
    public class UserAccountRolePermissionSection
    {
        public long UserAccountRoleId { get; set; }
        public long UserAccountPermissionId { get; set; }
        public long AppSectionId { get; set; }
        public DateTime DateCreated { get; set; }

        public AppSection? AppSection { get; set; }

        public UserAccountPermission? UserAccountPermission { get; set; }

        public UserAccountRole? UserAccountRole { get; set; }
    }
}
