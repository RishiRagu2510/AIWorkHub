using System;
using System.Collections.Generic;

namespace AIWorkHub.Database.Migrations.Jira.Entities;

public partial class WorkflowTransition
{
    public long Id { get; set; }

    public long TenantId { get; set; }

    public long WorkflowId { get; set; }

    public long? FromStatusId { get; set; }

    public long ToStatusId { get; set; }

    public string Code { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string? RequiresPermission { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual WorkflowStatus? FromStatus { get; set; }

    public virtual WorkflowStatus ToStatus { get; set; } = null!;

    public virtual Workflow Workflow { get; set; } = null!;
}
