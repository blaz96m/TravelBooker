using TravelBooker.Infrastructure.Common.Models;

namespace TravelBooker.Infrastructure.Entities;

public partial class AppSectionEntity : BaseEntity
{
    public string Name { get; set; } = null!;

    public virtual ICollection<UserAccountRolePermissionSectionEntity> UserAccountRolePermissionSections { get; set; } = new List<UserAccountRolePermissionSectionEntity>();
}
