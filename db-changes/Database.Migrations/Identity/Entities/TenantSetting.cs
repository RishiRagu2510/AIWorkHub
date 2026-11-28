using System;
using System.Collections.Generic;

namespace AIWorkHub.Database.Migrations.Identity.Entities;

public partial class TenantSetting
{
    public long Id { get; set; }

    public long TenantId { get; set; }

    public string Timezone { get; set; } = null!;

    public string Locale { get; set; } = null!;

    public string Settings { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual Tenant Tenant { get; set; } = null!;
}
