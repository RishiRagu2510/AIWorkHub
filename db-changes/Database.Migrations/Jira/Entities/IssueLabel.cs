using System;
using System.Collections.Generic;

namespace AIWorkHub.Database.Migrations.Jira.Entities;

public partial class IssueLabel
{
    public long Id { get; set; }

    public long TenantId { get; set; }

    public long IssueId { get; set; }

    public string Label { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public virtual Issue Issue { get; set; } = null!;

    public virtual Issue IssueNavigation { get; set; } = null!;
}
