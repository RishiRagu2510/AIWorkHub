using System;
using System.Collections.Generic;

namespace AIWorkHub.Database.Migrations.Identity.Entities;

public partial class EmployeeCareerHistory
{
    public long Id { get; set; }

    public long TenantId { get; set; }

    public long EmployeeId { get; set; }

    public DateOnly? EffectiveDate { get; set; }

    public DateTime RecordedAt { get; set; }

    public long RecordedBy { get; set; }

    public string ChangeType { get; set; } = null!;

    public string Snapshot { get; set; } = null!;

    public string? Note { get; set; }

    public virtual Employee Employee { get; set; } = null!;

    public virtual User RecordedByNavigation { get; set; } = null!;

    public virtual Tenant Tenant { get; set; } = null!;
}
