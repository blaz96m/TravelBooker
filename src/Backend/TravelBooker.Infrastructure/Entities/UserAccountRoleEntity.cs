using TravelBooker.Infrastructure.Common.Models;

namespace TravelBooker.Infrastructure.Entities;

public partial class UserAccountRoleEntity : BaseEntity
{
    public string Name { get; set; } = null!;

    public virtual ICollection<UserAccountLoginRoleEntity> UserAccountLoginRoles { get; set; } = new List<UserAccountLoginRoleEntity>();

    public virtual ICollection<UserAccountRolePermissionSectionEntity> UserAccountRolePermissionSections { get; set; } = new List<UserAccountRolePermissionSectionEntity>();
}
