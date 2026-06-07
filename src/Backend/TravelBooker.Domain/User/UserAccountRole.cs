namespace TravelBooker.Domain.User
{
    public class UserAccountRole
    {
        public long Id { get; set; }
        public required string Name { get; set; }

        public DateTime DateCreated { get; set; }

        public DateTime DateUpdated { get; set; }

        public IEnumerable<UserAccountLoginRole>? UserAccountLoginRoles { get; set; }

        public ICollection<UserAccountRolePermissionSection>? UserAccountRolePermissionSections { get; set; }
    }
}
