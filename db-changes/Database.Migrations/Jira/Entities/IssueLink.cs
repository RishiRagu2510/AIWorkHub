using System;
using System.Collections.Generic;

namespace AIWorkHub.Database.Migrations.Jira.Entities;

public partial class IssueLink
{
    public long Id { get; set; }

    public long TenantId { get; set; }

    public long SourceIssueId { get; set; }

    public long TargetIssueId { get; set; }

    public string LinkType { get; set; } = null!;

    public long CreatedByUserId { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Issue SourceIssue { get; set; } = null!;

    public virtual Issue TargetIssue { get; set; } = null!;
}
