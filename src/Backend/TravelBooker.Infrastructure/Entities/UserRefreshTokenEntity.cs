using TravelBooker.Infrastructure.Common.Models;

namespace TravelBooker.Infrastructure.Entities;

public partial class UserRefreshTokenEntity : BaseEntity
{
    public long UserSessionId { get; set; }

    public string TokenHash { get; set; } = null!;

    public DateTime ExpiresAt { get; set; }

    public DateTime LastActivityAt { get; set; }

    public virtual UserSessionEntity UserSession { get; set; } = null!;
}
