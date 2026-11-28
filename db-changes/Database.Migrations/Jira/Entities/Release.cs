using System;
using System.Collections.Generic;

namespace AIWorkHub.Database.Migrations.Jira.Entities;

public partial class Release
{
    public long Id { get; set; }

    public long TenantId { get; set; }

    public long ProjectId { get; set; }

    public string Name { get; set; } = null!;

    public string Version { get; set; } = null!;

    public string? Description { get; set; }

    public string Status { get; set; } = null!;

    public DateOnly? StartDate { get; set; }

    public DateOnly? ReleaseDate { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual ICollection<IssueRelease> IssueReleases { get; set; } = new List<IssueRelease>();

    public virtual Project Project { get; set; } = null!;

    public virtual Project ProjectNavigation { get; set; } = null!;
}
