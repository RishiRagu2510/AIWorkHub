using System;
using System.Collections.Generic;

namespace AIWorkHub.Database.Migrations.Identity.Entities;

public partial class TeamMember
{
    public long TeamId { get; set; }

    public long UserId { get; set; }

    public DateTime JoinedAt { get; set; }

    public virtual Team Team { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
