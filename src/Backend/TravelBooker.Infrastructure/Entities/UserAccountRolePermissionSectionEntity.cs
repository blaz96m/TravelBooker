using System;
using System.Collections.Generic;
using TravelBooker.Infrastructure.Common.Models;

namespace TravelBooker.Infrastructure.Entities;

public partial class UserAccountRolePermissionSectionEntity : BaseJunctionEntity
{
    public long UserAccountRoleId { get; set; }

    public long UserAccountPermissionId { get; set; }

    public long AppSectionId { get; set; }

    public DateTime DateUpdated { get; set; }

    public virtual AppSectionEntity AppSection { get; set; } = null!;

    public virtual UserAccountPermissionEntity UserAccountPermission { get; set; } = null!;

    public virtual UserAccountRoleEntity UserAccountRole { get; set; } = null!;
}
