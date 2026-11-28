using System;
using System.Collections.Generic;

namespace AIWorkHub.Database.Migrations.Jira.Entities;

public partial class Project
{
    public long Id { get; set; }

    public long TenantId { get; set; }

    public string Key { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public string ProjectType { get; set; } = null!;

    public string Status { get; set; } = null!;

    public long? ProjectLeadUserId { get; set; }

    public long? ParentProjectId { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public long AccountId { get; set; }

    public string DisplayName { get; set; } = null!;

    public virtual Account Account { get; set; } = null!;

    public virtual ICollection<Board> Boards { get; set; } = new List<Board>();

    public virtual ICollection<Component> ComponentProjectNavigations { get; set; } = new List<Component>();

    public virtual ICollection<Component> ComponentProjects { get; set; } = new List<Component>();

    public virtual ICollection<Project> InverseProjectNavigation { get; set; } = new List<Project>();

    public virtual ICollection<Issue> Issues { get; set; } = new List<Issue>();

    public virtual ICollection<ProjectAllocation> ProjectAllocations { get; set; } = new List<ProjectAllocation>();

    public virtual ICollection<ProjectMember> ProjectMembers { get; set; } = new List<ProjectMember>();

    public virtual Project? ProjectNavigation { get; set; }

    public virtual ICollection<ProjectRepository> ProjectRepositories { get; set; } = new List<ProjectRepository>();

    public virtual ICollection<Release> ReleaseProjectNavigations { get; set; } = new List<Release>();

    public virtual ICollection<Release> ReleaseProjects { get; set; } = new List<Release>();

    public virtual ICollection<Sprint> SprintProjectNavigations { get; set; } = new List<Sprint>();

    public virtual ICollection<Sprint> SprintProjects { get; set; } = new List<Sprint>();

    public virtual ICollection<WorkLog> WorkLogs { get; set; } = new List<WorkLog>();

    public virtual ICollection<Workflow> Workflows { get; set; } = new List<Workflow>();
}
