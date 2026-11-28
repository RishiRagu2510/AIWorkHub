using System;
using System.Collections.Generic;

namespace AIWorkHub.Database.Migrations.Jira.Entities;

public partial class SprintIssue
{
    public long SprintId { get; set; }

    public long IssueId { get; set; }

    public DateTime AddedAt { get; set; }

    public virtual Issue Issue { get; set; } = null!;

    public virtual Sprint Sprint { get; set; } = null!;
}
