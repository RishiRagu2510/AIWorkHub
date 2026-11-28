using System;
using System.Collections.Generic;

namespace AIWorkHub.Database.Migrations.Jira.Entities;

public partial class IssueAssignee
{
    public long TenantId { get; set; }

    public long ProjectId { get; set; }

    public long IssueId { get; set; }

    public long UserId { get; set; }

    public DateTime AssignedAt { get; set; }

    public virtual Issue Issue { get; set; } = null!;
}
