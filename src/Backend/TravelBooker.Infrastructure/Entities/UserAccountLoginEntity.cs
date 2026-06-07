using System;
using System.Collections.Generic;
using TravelBooker.Infrastructure.Common.Models;

namespace TravelBooker.Infrastructure.Entities;

public partial class UserAccountLoginEntity : BaseEntity
{
    public string Email { get; set; } = null!;

    public string Password { get; set; } = null!;

    public bool IsVerified { get; set; }

    public bool IsDeactivationNotificationSent { get; set; }

    public virtual ICollection<UserAccountLoginRoleEntity> UserAccountLoginRoles { get; set; } = new List<UserAccountLoginRoleEntity>();

    public virtual ICollection<UserAccountTokenEntity> UserAccountTokens { get; set; } = new List<UserAccountTokenEntity>();
}
