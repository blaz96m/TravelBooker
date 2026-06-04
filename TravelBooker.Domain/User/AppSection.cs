namespace TravelBooker.Domain.User
{
    public class AppSection
    {
        public long Id { get; set; }

        public DateTime DateCreated { get; set; }

        public DateTime DateUpdated { get; set; }
        public required string Name { get; set; }

        public IEnumerable<UserAccountRolePermissionSection>? UserAccountRolePermissionSections { get; set; }
    }
}
