using System;
using System.Collections.Generic;
using TravelBooker.Infrastructure.Common.Models;

namespace TravelBooker.Infrastructure.Entities;

public partial class UserAccountPermissionEntity : BaseLookupEntity
{
    public string? Description { get; set; }
}
