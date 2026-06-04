using System;
using System.Collections.Generic;
using TravelBooker.Infrastructure.Common.Models;

namespace TravelBooker.Infrastructure.Entities;

public partial class UserAccountPermissionEntity : BaseEntity
{
    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public virtual ICollection<UserAccountRolePermissionSectionEntity> UserAccountRolePermissionSections { get; set; } = new List<UserAccountRolePermissionSectionEntity>();
}
