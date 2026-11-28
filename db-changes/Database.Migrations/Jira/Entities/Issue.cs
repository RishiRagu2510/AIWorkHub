using System;
using System.Collections.Generic;

namespace AIWorkHub.Database.Migrations.Jira.Entities;

public partial class Issue
{
    public long Id { get; set; }

    public long TenantId { get; set; }

    public long ProjectId { get; set; }

    public long IssueNumber { get; set; }

    public string IssueKey { get; set; } = null!;

    public string IssueType { get; set; } = null!;

    public string Summary { get; set; } = null!;

    public string? Description { get; set; }

    public string StatusCode { get; set; } = null!;

    public string Priority { get; set; } = null!;

    public long ReporterUserId { get; set; }

    public long? AssigneeUserId { get; set; }

    public long? ParentIssueId { get; set; }

    public long? ComponentId { get; set; }

    public decimal? StoryPoints { get; set; }

    public DateOnly? DueDate { get; set; }

    public DateTime? ResolvedAt { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public bool IsDeleted { get; set; }

    public DateTime? DeletedAt { get; set; }

    public long? DeletedByUserId { get; set; }

    public int OriginalEstimateMinutes { get; set; }

    public int RemainingEstimateMinutes { get; set; }

    public long LoggedTimeMinutes { get; set; }

    public long BacklogOrder { get; set; }

    public virtual Component? Component { get; set; }

    public virtual ICollection<EmployeeOnboardingRequest> EmployeeOnboardingRequests { get; set; } = new List<EmployeeOnboardingRequest>();

    public virtual ICollection<Issue> InverseParentIssue { get; set; } = new List<Issue>();

    public virtual ICollection<IssueAssignee> IssueAssignees { get; set; } = new List<IssueAssignee>();

    public virtual ICollection<IssueAttachment> IssueAttachments { get; set; } = new List<IssueAttachment>();

    public virtual ICollection<IssueComment> IssueComments { get; set; } = new List<IssueComment>();

    public virtual ICollection<IssueHistory> IssueHistories { get; set; } = new List<IssueHistory>();

    public virtual ICollection<IssueLabel> IssueLabelIssueNavigations { get; set; } = new List<IssueLabel>();

    public virtual ICollection<IssueLabel> IssueLabelIssues { get; set; } = new List<IssueLabel>();

    public virtual ICollection<IssueLink> IssueLinkSourceIssues { get; set; } = new List<IssueLink>();

    public virtual ICollection<IssueLink> IssueLinkTargetIssues { get; set; } = new List<IssueLink>();

    public virtual ICollection<IssueRelease> IssueReleases { get; set; } = new List<IssueRelease>();

    public virtual Issue? ParentIssue { get; set; }

    public virtual Project Project { get; set; } = null!;

    public virtual ICollection<SprintIssue> SprintIssues { get; set; } = new List<SprintIssue>();

    public virtual ICollection<WorkLog> WorkLogs { get; set; } = new List<WorkLog>();
}
