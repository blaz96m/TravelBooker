namespace TravelBooker.Infrastructure.Entities
{
    public partial class UserAccountLoginEntity
    {
        public virtual ICollection<UserAccountRoleEntity> UserAccountRoles { get; set; } = new List<UserAccountRoleEntity>();
    }
}
