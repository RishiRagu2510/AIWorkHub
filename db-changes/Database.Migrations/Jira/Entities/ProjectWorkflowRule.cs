using System;
using System.Collections.Generic;

namespace AIWorkHub.Database.Migrations.Jira.Entities;

public partial class ProjectWorkflowRule
{
    public long TenantId { get; set; }

    public long ProjectId { get; set; }

    public string Definition { get; set; } = null!;
}
