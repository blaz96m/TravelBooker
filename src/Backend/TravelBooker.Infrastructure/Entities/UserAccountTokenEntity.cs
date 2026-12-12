using System;
using System.Collections.Generic;
using TravelBooker.Infrastructure.Common.Models;

namespace TravelBooker.Infrastructure.Entities;

public partial class UserAccountTokenEntity : BaseEntity
{
    public string? Token { get; set; }

    public long UserAccountLoginId { get; set; }

    public int TokenType { get; set; }

    public DateTime? ExpiryDate { get; set; }

    public virtual UserAccountLoginEntity UserAccountLogin { get; set; } = null!;
}
