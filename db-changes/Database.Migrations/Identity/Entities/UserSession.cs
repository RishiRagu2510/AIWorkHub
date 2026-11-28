using System;
using System.Collections.Generic;

namespace AIWorkHub.Database.Migrations.Identity.Entities;

public partial class UserSession
{
    public long Id { get; set; }

    public long UserId { get; set; }

    public string SessionTokenHash { get; set; } = null!;

    public DateTime ExpiresAt { get; set; }

    public DateTime? RevokedAt { get; set; }

    public DateTime? LastSeenAt { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public string LoginMethod { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
