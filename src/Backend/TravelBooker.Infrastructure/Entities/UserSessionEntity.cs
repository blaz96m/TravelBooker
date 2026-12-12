using System.Net;
using TravelBooker.Infrastructure.Common.Models;

namespace TravelBooker.Infrastructure.Entities;

public partial class UserSessionEntity : BaseEntity
{
    public IPAddress? Ip { get; set; }

    public string? Device { get; set; }

    public long UserAccountLoginId { get; set; }

    public virtual UserAccountLoginEntity UserAccountLogin { get; set; } = null!;

    public virtual ICollection<UserRefreshTokenEntity> UserRefreshTokens { get; set; } = new List<UserRefreshTokenEntity>();
}
