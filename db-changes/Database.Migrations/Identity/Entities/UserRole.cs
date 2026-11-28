using System;
using System.Collections.Generic;

namespace AIWorkHub.Database.Migrations.Identity.Entities;

public partial class UserRole
{
    public long TenantId { get; set; }

    public long UserId { get; set; }

    public long RoleId { get; set; }

    public DateTime AssignedAt { get; set; }

    public virtual Role Role { get; set; } = null!;

    public virtual Tenant Tenant { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
