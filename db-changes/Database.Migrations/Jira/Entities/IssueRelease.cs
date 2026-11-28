using System;
using System.Collections.Generic;

namespace AIWorkHub.Database.Migrations.Jira.Entities;

public partial class IssueRelease
{
    public long TenantId { get; set; }

    public long ProjectId { get; set; }

    public long IssueId { get; set; }

    public long ReleaseId { get; set; }

    public string Kind { get; set; } = null!;

    public virtual Issue Issue { get; set; } = null!;

    public virtual Release Release { get; set; } = null!;
}
