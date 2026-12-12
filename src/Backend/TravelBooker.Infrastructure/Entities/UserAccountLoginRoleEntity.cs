using System;
using System.Collections.Generic;
using TravelBooker.Infrastructure.Common.Models;

namespace TravelBooker.Infrastructure.Entities;

public partial class UserAccountLoginRoleEntity : BaseJunctionEntity
{
    public long UserAccountLoginId { get; set; }

    public long UserAccountRoleId { get; set; }

    public DateTime DateUpdated { get; set; }

    public virtual UserAccountLoginEntity UserAccountLogin { get; set; } = null!;

    public virtual UserAccountRoleEntity UserAccountRole { get; set; } = null!;
}
