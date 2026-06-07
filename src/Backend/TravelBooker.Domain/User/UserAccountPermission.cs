namespace TravelBooker.Domain.User
{
    public class UserAccountPermission
    {
        public long Id { get; set; }
        public required string Name { get; set; }
        public string? Description { get; set; }

        public DateTime DateCreated { get; set; }

        public DateTime DateUpdated { get; set; }

        public IEnumerable<UserAccountRolePermissionSection>? UserAccountRolePermissionSections { get; set; }

    }
}
