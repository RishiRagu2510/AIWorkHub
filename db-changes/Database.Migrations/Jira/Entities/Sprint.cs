using System;
using System.Collections.Generic;

namespace AIWorkHub.Database.Migrations.Jira.Entities;

public partial class Sprint
{
    public long Id { get; set; }

    public long TenantId { get; set; }

    public long ProjectId { get; set; }

    public string Name { get; set; } = null!;

    public string? Goal { get; set; }

    public string Status { get; set; } = null!;

    public DateOnly? StartDate { get; set; }

    public DateOnly? EndDate { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public long? BoardId { get; set; }

    public virtual Board? Board { get; set; }

    public virtual Project Project { get; set; } = null!;

    public virtual Project ProjectNavigation { get; set; } = null!;

    public virtual ICollection<SprintIssue> SprintIssues { get; set; } = new List<SprintIssue>();
}
