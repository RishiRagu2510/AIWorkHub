using System;
using System.Collections.Generic;
using AIWorkHub.Database.Migrations.Jira.Entities;
using Microsoft.EntityFrameworkCore;

namespace AIWorkHub.Database.Migrations.Jira;

public partial class JiraSchemaContext : DbContext
{
    public JiraSchemaContext(DbContextOptions<JiraSchemaContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Account> Accounts { get; set; }

    public virtual DbSet<Board> Boards { get; set; }

    public virtual DbSet<BoardColumn> BoardColumns { get; set; }

    public virtual DbSet<Component> Components { get; set; }

    public virtual DbSet<EmployeeOnboardingRequest> EmployeeOnboardingRequests { get; set; }

    public virtual DbSet<Issue> Issues { get; set; }

    public virtual DbSet<IssueActivity> IssueActivities { get; set; }

    public virtual DbSet<IssueAssignee> IssueAssignees { get; set; }

    public virtual DbSet<IssueAttachment> IssueAttachments { get; set; }

    public virtual DbSet<IssueComment> IssueComments { get; set; }

    public virtual DbSet<IssueFileObject> IssueFileObjects { get; set; }

    public virtual DbSet<IssueHistory> IssueHistories { get; set; }

    public virtual DbSet<IssueLabel> IssueLabels { get; set; }

    public virtual DbSet<IssueLink> IssueLinks { get; set; }

    public virtual DbSet<IssueRelease> IssueReleases { get; set; }

    public virtual DbSet<IssueWatcher> IssueWatchers { get; set; }

    public virtual DbSet<Notification> Notifications { get; set; }

    public virtual DbSet<OutboxMessage> OutboxMessages { get; set; }

    public virtual DbSet<Project> Projects { get; set; }

    public virtual DbSet<ProjectAllocation> ProjectAllocations { get; set; }

    public virtual DbSet<ProjectMember> ProjectMembers { get; set; }

    public virtual DbSet<ProjectRepository> ProjectRepositories { get; set; }

    public virtual DbSet<ProjectWorkflowRule> ProjectWorkflowRules { get; set; }

    public virtual DbSet<Release> Releases { get; set; }

    public virtual DbSet<RequestReplay> RequestReplays { get; set; }

    public virtual DbSet<Sprint> Sprints { get; set; }

    public virtual DbSet<SprintIssue> SprintIssues { get; set; }

    public virtual DbSet<TimesheetPeriod> TimesheetPeriods { get; set; }

    public virtual DbSet<UserWorkspacePreference> UserWorkspacePreferences { get; set; }

    public virtual DbSet<WorkLog> WorkLogs { get; set; }

    public virtual DbSet<Workflow> Workflows { get; set; }

    public virtual DbSet<WorkflowStatus> WorkflowStatuses { get; set; }

    public virtual DbSet<WorkflowTransition> WorkflowTransitions { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Account>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("accounts_pkey");

            entity.ToTable("accounts");

            entity.HasIndex(e => new { e.TenantId, e.Id }, "uq_accounts_tenant_id_id").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.Name)
                .HasMaxLength(200)
                .HasColumnName("name");
            entity.Property(e => e.Status)
                .HasMaxLength(30)
                .HasDefaultValueSql("'ACTIVE'::character varying")
                .HasColumnName("status");
            entity.Property(e => e.TenantId).HasColumnName("tenant_id");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("updated_at");
        });

        modelBuilder.Entity<Board>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("boards_pkey");

            entity.ToTable("boards");

            entity.HasIndex(e => e.ProjectId, "idx_boards_project_id");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.BoardType)
                .HasMaxLength(30)
                .HasDefaultValueSql("'SCRUM'::character varying")
                .HasColumnName("board_type");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("created_at");
            entity.Property(e => e.FilterDefinition)
                .HasDefaultValueSql("'{}'::jsonb")
                .HasColumnType("jsonb")
                .HasColumnName("filter_definition");
            entity.Property(e => e.Name)
                .HasMaxLength(200)
                .HasColumnName("name");
            entity.Property(e => e.ProjectId).HasColumnName("project_id");
            entity.Property(e => e.TenantId).HasColumnName("tenant_id");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.Project).WithMany(p => p.Boards)
                .HasForeignKey(d => d.ProjectId)
                .HasConstraintName("fk_boards_project");
        });

        modelBuilder.Entity<BoardColumn>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("board_columns_pkey");

            entity.ToTable("board_columns");

            entity.HasIndex(e => e.BoardId, "idx_board_columns_board_id");

            entity.HasIndex(e => new { e.BoardId, e.Position }, "uq_board_columns_position").IsUnique();

            entity.HasIndex(e => new { e.BoardId, e.StatusCode }, "uq_board_columns_status").IsUnique();

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.BoardId).HasColumnName("board_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("created_at");
            entity.Property(e => e.Name)
                .HasMaxLength(150)
                .HasColumnName("name");
            entity.Property(e => e.Position).HasColumnName("position");
            entity.Property(e => e.StatusCode)
                .HasMaxLength(50)
                .HasColumnName("status_code");

            entity.HasOne(d => d.Board).WithMany(p => p.BoardColumns)
                .HasForeignKey(d => d.BoardId)
                .HasConstraintName("fk_board_columns_board");
        });

        modelBuilder.Entity<Component>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("components_pkey");

            entity.ToTable("components");

            entity.HasIndex(e => new { e.ProjectId, e.Name }, "uq_components_project_name").IsUnique();

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("created_at");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.LeadUserId).HasColumnName("lead_user_id");
            entity.Property(e => e.Name)
                .HasMaxLength(150)
                .HasColumnName("name");
            entity.Property(e => e.ProjectId).HasColumnName("project_id");
            entity.Property(e => e.TenantId).HasColumnName("tenant_id");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.Project).WithMany(p => p.ComponentProjects)
                .HasForeignKey(d => d.ProjectId)
                .HasConstraintName("fk_components_project");

            entity.HasOne(d => d.ProjectNavigation).WithMany(p => p.ComponentProjectNavigations)
                .HasPrincipalKey(p => new { p.TenantId, p.Id })
                .HasForeignKey(d => new { d.TenantId, d.ProjectId })
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_components_tenant_project");
        });

        modelBuilder.Entity<EmployeeOnboardingRequest>(entity =>
        {
            entity.HasKey(e => e.IssueId).HasName("employee_onboarding_requests_pkey");

            entity.ToTable("employee_onboarding_requests");

            entity.HasIndex(e => new { e.TenantId, e.Status }, "ix_employee_onboarding_tenant_status");

            entity.Property(e => e.IssueId)
                .ValueGeneratedNever()
                .HasColumnName("issue_id");
            entity.Property(e => e.Data)
                .HasColumnType("jsonb")
                .HasColumnName("data");
            entity.Property(e => e.EmployeeId).HasColumnName("employee_id");
            entity.Property(e => e.ReviewNote).HasColumnName("review_note");
            entity.Property(e => e.ReviewedAt).HasColumnName("reviewed_at");
            entity.Property(e => e.ReviewedBy).HasColumnName("reviewed_by");
            entity.Property(e => e.Revision)
                .HasDefaultValue(1)
                .HasColumnName("revision");
            entity.Property(e => e.Status)
                .HasDefaultValueSql("'SUBMITTED'::text")
                .HasColumnName("status");
            entity.Property(e => e.TenantId).HasColumnName("tenant_id");

            entity.HasOne(d => d.Issue).WithMany(p => p.EmployeeOnboardingRequests)
                .HasPrincipalKey(p => new { p.TenantId, p.Id })
                .HasForeignKey(d => new { d.TenantId, d.IssueId })
                .HasConstraintName("employee_onboarding_requests_tenant_id_issue_id_fkey");
        });

        modelBuilder.Entity<Issue>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("issues_pkey");

            entity.ToTable("issues");

            entity.HasIndex(e => e.AssigneeUserId, "idx_issues_assignee_user_id");

            entity.HasIndex(e => e.ComponentId, "idx_issues_component_id");

            entity.HasIndex(e => e.ParentIssueId, "idx_issues_parent_issue_id");

            entity.HasIndex(e => new { e.ProjectId, e.Priority }, "idx_issues_priority");

            entity.HasIndex(e => e.ProjectId, "idx_issues_project_id");

            entity.HasIndex(e => e.ReporterUserId, "idx_issues_reporter_user_id");

            entity.HasIndex(e => new { e.ProjectId, e.StatusCode }, "idx_issues_status");

            entity.HasIndex(e => e.TenantId, "idx_issues_tenant_id");

            entity.HasIndex(e => new { e.TenantId, e.ProjectId, e.BacklogOrder, e.Id }, "ix_backlog_order");

            entity.HasIndex(e => new { e.TenantId, e.IsDeleted }, "ix_issues_tenant_deleted");

            entity.HasIndex(e => e.IssueKey, "uq_issues_issue_key").IsUnique();

            entity.HasIndex(e => new { e.TenantId, e.Id }, "uq_issues_label_scope").IsUnique();

            entity.HasIndex(e => new { e.ProjectId, e.IssueNumber }, "uq_issues_project_issue_number").IsUnique();

            entity.HasIndex(e => new { e.TenantId, e.ProjectId, e.Id }, "uq_issues_worklog_scope").IsUnique();

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.AssigneeUserId).HasColumnName("assignee_user_id");
            entity.Property(e => e.BacklogOrder).HasColumnName("backlog_order");
            entity.Property(e => e.ComponentId).HasColumnName("component_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("created_at");
            entity.Property(e => e.DeletedAt).HasColumnName("deleted_at");
            entity.Property(e => e.DeletedByUserId).HasColumnName("deleted_by_user_id");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.DueDate).HasColumnName("due_date");
            entity.Property(e => e.IsDeleted).HasColumnName("is_deleted");
            entity.Property(e => e.IssueKey)
                .HasMaxLength(50)
                .HasColumnName("issue_key");
            entity.Property(e => e.IssueNumber)
                .ValueGeneratedOnAdd()
                .UseIdentityAlwaysColumn()
                .HasColumnName("issue_number");
            entity.Property(e => e.IssueType)
                .HasMaxLength(30)
                .HasDefaultValueSql("'TASK'::character varying")
                .HasColumnName("issue_type");
            entity.Property(e => e.LoggedTimeMinutes).HasColumnName("logged_time_minutes");
            entity.Property(e => e.OriginalEstimateMinutes).HasColumnName("original_estimate_minutes");
            entity.Property(e => e.ParentIssueId).HasColumnName("parent_issue_id");
            entity.Property(e => e.Priority)
                .HasMaxLength(30)
                .HasDefaultValueSql("'MEDIUM'::character varying")
                .HasColumnName("priority");
            entity.Property(e => e.ProjectId).HasColumnName("project_id");
            entity.Property(e => e.RemainingEstimateMinutes).HasColumnName("remaining_estimate_minutes");
            entity.Property(e => e.ReporterUserId).HasColumnName("reporter_user_id");
            entity.Property(e => e.ResolvedAt).HasColumnName("resolved_at");
            entity.Property(e => e.StatusCode)
                .HasMaxLength(50)
                .HasDefaultValueSql("'TODO'::character varying")
                .HasColumnName("status_code");
            entity.Property(e => e.StoryPoints)
                .HasPrecision(8, 2)
                .HasColumnName("story_points");
            entity.Property(e => e.Summary)
                .HasMaxLength(500)
                .HasColumnName("summary");
            entity.Property(e => e.TenantId).HasColumnName("tenant_id");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.Component).WithMany(p => p.Issues)
                .HasForeignKey(d => d.ComponentId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_issues_component");

            entity.HasOne(d => d.ParentIssue).WithMany(p => p.InverseParentIssue)
                .HasForeignKey(d => d.ParentIssueId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_issues_parent");

            entity.HasOne(d => d.Project).WithMany(p => p.Issues)
                .HasForeignKey(d => d.ProjectId)
                .HasConstraintName("fk_issues_project");
        });

        modelBuilder.Entity<IssueActivity>(entity =>
        {
            entity.HasKey(e => e.EventId).HasName("issue_activity_pkey");

            entity.ToTable("issue_activity");

            entity.HasIndex(e => new { e.TenantId, e.EntityType, e.EntityId, e.OccurredAt }, "ix_issue_activity_scope");

            entity.Property(e => e.EventId)
                .ValueGeneratedNever()
                .HasColumnName("event_id");
            entity.Property(e => e.Action).HasColumnName("action");
            entity.Property(e => e.ActorUserId).HasColumnName("actor_user_id");
            entity.Property(e => e.EntityId).HasColumnName("entity_id");
            entity.Property(e => e.EntityType).HasColumnName("entity_type");
            entity.Property(e => e.NewValues).HasColumnName("new_values");
            entity.Property(e => e.OccurredAt).HasColumnName("occurred_at");
            entity.Property(e => e.OldValues).HasColumnName("old_values");
            entity.Property(e => e.ProjectId).HasColumnName("project_id");
            entity.Property(e => e.TenantId).HasColumnName("tenant_id");
        });

        modelBuilder.Entity<IssueAssignee>(entity =>
        {
            entity.HasKey(e => new { e.IssueId, e.UserId }).HasName("pk_issue_assignees");

            entity.ToTable("issue_assignees");

            entity.HasIndex(e => new { e.TenantId, e.UserId }, "ix_issue_assignees_tenant_user");

            entity.Property(e => e.IssueId).HasColumnName("issue_id");
            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.AssignedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("assigned_at");
            entity.Property(e => e.ProjectId).HasColumnName("project_id");
            entity.Property(e => e.TenantId).HasColumnName("tenant_id");

            entity.HasOne(d => d.Issue).WithMany(p => p.IssueAssignees)
                .HasForeignKey(d => d.IssueId)
                .HasConstraintName("fk_issue_assignees_issue");
        });

        modelBuilder.Entity<IssueAttachment>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("issue_attachments_pkey");

            entity.ToTable("issue_attachments");

            entity.HasIndex(e => e.IssueId, "idx_issue_attachments_issue_id");

            entity.HasIndex(e => e.ObjectKey, "idx_issue_attachments_object_key");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.ContentType)
                .HasMaxLength(200)
                .HasColumnName("content_type");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("created_at");
            entity.Property(e => e.FileName)
                .HasMaxLength(500)
                .HasColumnName("file_name");
            entity.Property(e => e.FileSizeBytes).HasColumnName("file_size_bytes");
            entity.Property(e => e.IssueId).HasColumnName("issue_id");
            entity.Property(e => e.ObjectKey)
                .HasMaxLength(1000)
                .HasColumnName("object_key");
            entity.Property(e => e.TenantId).HasColumnName("tenant_id");
            entity.Property(e => e.UploadedByUserId).HasColumnName("uploaded_by_user_id");

            entity.HasOne(d => d.Issue).WithMany(p => p.IssueAttachments)
                .HasForeignKey(d => d.IssueId)
                .HasConstraintName("fk_issue_attachments_issue");
        });

        modelBuilder.Entity<IssueComment>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("issue_comments_pkey");

            entity.ToTable("issue_comments");

            entity.HasIndex(e => e.AuthorUserId, "idx_issue_comments_author_user_id");

            entity.HasIndex(e => e.IssueId, "idx_issue_comments_issue_id");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.AuthorUserId).HasColumnName("author_user_id");
            entity.Property(e => e.Body).HasColumnName("body");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("created_at");
            entity.Property(e => e.IssueId).HasColumnName("issue_id");
            entity.Property(e => e.TenantId).HasColumnName("tenant_id");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.Issue).WithMany(p => p.IssueComments)
                .HasForeignKey(d => d.IssueId)
                .HasConstraintName("fk_issue_comments_issue");
        });

        modelBuilder.Entity<IssueFileObject>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("issue_file_objects_pkey");

            entity.ToTable("issue_file_objects");

            entity.HasIndex(e => new { e.TenantId, e.IssueId }, "ix_issue_file_objects_scope");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.AuthorUserId).HasColumnName("author_user_id");
            entity.Property(e => e.CreatedAt).HasColumnName("created_at");
            entity.Property(e => e.IssueId).HasColumnName("issue_id");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasColumnName("name");
            entity.Property(e => e.Size).HasColumnName("size");
            entity.Property(e => e.TenantId).HasColumnName("tenant_id");
        });

        modelBuilder.Entity<IssueHistory>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("issue_history_pkey");

            entity.ToTable("issue_history");

            entity.HasIndex(e => e.ChangedByUserId, "idx_issue_history_changed_by");

            entity.HasIndex(e => new { e.IssueId, e.CreatedAt }, "idx_issue_history_created_at");

            entity.HasIndex(e => e.IssueId, "idx_issue_history_issue_id");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.ChangedByUserId).HasColumnName("changed_by_user_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("created_at");
            entity.Property(e => e.FieldName)
                .HasMaxLength(100)
                .HasColumnName("field_name");
            entity.Property(e => e.IssueId).HasColumnName("issue_id");
            entity.Property(e => e.NewValue).HasColumnName("new_value");
            entity.Property(e => e.OldValue).HasColumnName("old_value");
            entity.Property(e => e.TenantId).HasColumnName("tenant_id");

            entity.HasOne(d => d.Issue).WithMany(p => p.IssueHistories)
                .HasForeignKey(d => d.IssueId)
                .HasConstraintName("fk_issue_history_issue");
        });

        modelBuilder.Entity<IssueLabel>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("issue_labels_pkey");

            entity.ToTable("issue_labels");

            entity.HasIndex(e => e.IssueId, "idx_issue_labels_issue_id");

            entity.HasIndex(e => e.Label, "idx_issue_labels_label");

            entity.HasIndex(e => new { e.TenantId, e.Label, e.IssueId }, "ix_labels_tenant_label");

            entity.HasIndex(e => new { e.IssueId, e.Label }, "uq_issue_labels").IsUnique();

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("created_at");
            entity.Property(e => e.IssueId).HasColumnName("issue_id");
            entity.Property(e => e.Label)
                .HasMaxLength(100)
                .HasColumnName("label");
            entity.Property(e => e.TenantId).HasColumnName("tenant_id");

            entity.HasOne(d => d.Issue).WithMany(p => p.IssueLabelIssues)
                .HasForeignKey(d => d.IssueId)
                .HasConstraintName("fk_issue_labels_issue");

            entity.HasOne(d => d.IssueNavigation).WithMany(p => p.IssueLabelIssueNavigations)
                .HasPrincipalKey(p => new { p.TenantId, p.Id })
                .HasForeignKey(d => new { d.TenantId, d.IssueId })
                .HasConstraintName("fk_issue_labels_tenant_issue");
        });

        modelBuilder.Entity<IssueLink>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("issue_links_pkey");

            entity.ToTable("issue_links");

            entity.HasIndex(e => e.SourceIssueId, "idx_issue_links_source");

            entity.HasIndex(e => e.TargetIssueId, "idx_issue_links_target");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedByUserId).HasColumnName("created_by_user_id");
            entity.Property(e => e.LinkType)
                .HasMaxLength(50)
                .HasColumnName("link_type");
            entity.Property(e => e.SourceIssueId).HasColumnName("source_issue_id");
            entity.Property(e => e.TargetIssueId).HasColumnName("target_issue_id");
            entity.Property(e => e.TenantId).HasColumnName("tenant_id");

            entity.HasOne(d => d.SourceIssue).WithMany(p => p.IssueLinkSourceIssues)
                .HasForeignKey(d => d.SourceIssueId)
                .HasConstraintName("fk_issue_links_source");

            entity.HasOne(d => d.TargetIssue).WithMany(p => p.IssueLinkTargetIssues)
                .HasForeignKey(d => d.TargetIssueId)
                .HasConstraintName("fk_issue_links_target");
        });

        modelBuilder.Entity<IssueRelease>(entity =>
        {
            entity.HasKey(e => new { e.IssueId, e.ReleaseId, e.Kind }).HasName("issue_releases_pkey");

            entity.ToTable("issue_releases");

            entity.HasIndex(e => new { e.TenantId, e.ReleaseId, e.Kind, e.IssueId }, "ix_issue_releases_filter");

            entity.Property(e => e.IssueId).HasColumnName("issue_id");
            entity.Property(e => e.ReleaseId).HasColumnName("release_id");
            entity.Property(e => e.Kind)
                .HasMaxLength(10)
                .HasColumnName("kind");
            entity.Property(e => e.ProjectId).HasColumnName("project_id");
            entity.Property(e => e.TenantId).HasColumnName("tenant_id");

            entity.HasOne(d => d.Issue).WithMany(p => p.IssueReleases)
                .HasPrincipalKey(p => new { p.TenantId, p.ProjectId, p.Id })
                .HasForeignKey(d => new { d.TenantId, d.ProjectId, d.IssueId })
                .HasConstraintName("issue_releases_tenant_id_project_id_issue_id_fkey");

            entity.HasOne(d => d.Release).WithMany(p => p.IssueReleases)
                .HasPrincipalKey(p => new { p.TenantId, p.ProjectId, p.Id })
                .HasForeignKey(d => new { d.TenantId, d.ProjectId, d.ReleaseId })
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("issue_releases_tenant_id_project_id_release_id_fkey");
        });

        modelBuilder.Entity<IssueWatcher>(entity =>
        {
            entity.HasKey(e => new { e.TenantId, e.IssueId, e.UserId }).HasName("issue_watchers_pkey");

            entity.ToTable("issue_watchers");

            entity.Property(e => e.TenantId).HasColumnName("tenant_id");
            entity.Property(e => e.IssueId).HasColumnName("issue_id");
            entity.Property(e => e.UserId).HasColumnName("user_id");
        });

        modelBuilder.Entity<Notification>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("notifications_pkey");

            entity.ToTable("notifications");

            entity.HasIndex(e => new { e.TenantId, e.RecipientUserId, e.CreatedAt }, "ix_notifications_inbox");

            entity.HasIndex(e => new { e.TenantId, e.EventId, e.RecipientUserId }, "ux_notifications_event_recipient").IsUnique();

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.ActorUserId).HasColumnName("actor_user_id");
            entity.Property(e => e.CreatedAt).HasColumnName("created_at");
            entity.Property(e => e.EventId).HasColumnName("event_id");
            entity.Property(e => e.IssueId).HasColumnName("issue_id");
            entity.Property(e => e.Kind)
                .HasMaxLength(40)
                .HasColumnName("kind");
            entity.Property(e => e.ReadAt).HasColumnName("read_at");
            entity.Property(e => e.Reason)
                .HasMaxLength(2000)
                .HasColumnName("reason");
            entity.Property(e => e.RecipientUserId).HasColumnName("recipient_user_id");
            entity.Property(e => e.TenantId).HasColumnName("tenant_id");
            entity.Property(e => e.TimesheetPeriodId).HasColumnName("timesheet_period_id");

            entity.HasOne(d => d.TimesheetPeriod).WithMany(p => p.Notifications)
                .HasForeignKey(d => d.TimesheetPeriodId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("notifications_timesheet_period_id_fkey");
        });

        modelBuilder.Entity<OutboxMessage>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("outbox_messages_pkey");

            entity.ToTable("outbox_messages");

            entity.HasIndex(e => new { e.ProcessedAt, e.Id }, "idx_outbox_messages_cleanup").HasFilter("(processed_at IS NOT NULL)");

            entity.HasIndex(e => new { e.ProcessedAt, e.NextAttemptAt, e.LockedUntil, e.Id }, "idx_outbox_messages_pending_claim");

            entity.HasIndex(e => e.EventId, "uq_outbox_messages_event_id").IsUnique();

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.AttemptCount).HasColumnName("attempt_count");
            entity.Property(e => e.EventId).HasColumnName("event_id");
            entity.Property(e => e.EventType)
                .HasMaxLength(100)
                .HasColumnName("event_type");
            entity.Property(e => e.LastError).HasColumnName("last_error");
            entity.Property(e => e.LockedBy)
                .HasMaxLength(100)
                .HasColumnName("locked_by");
            entity.Property(e => e.LockedUntil).HasColumnName("locked_until");
            entity.Property(e => e.NextAttemptAt).HasColumnName("next_attempt_at");
            entity.Property(e => e.OccurredAt).HasColumnName("occurred_at");
            entity.Property(e => e.Payload)
                .HasColumnType("jsonb")
                .HasColumnName("payload");
            entity.Property(e => e.ProcessedAt).HasColumnName("processed_at");
            entity.Property(e => e.Topic)
                .HasMaxLength(200)
                .HasColumnName("topic");
        });

        modelBuilder.Entity<Project>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("projects_pkey");

            entity.ToTable("projects");

            entity.HasIndex(e => new { e.TenantId, e.AccountId }, "ix_projects_tenant_account");

            entity.HasIndex(e => new { e.TenantId, e.ParentProjectId }, "ix_projects_tenant_parent");

            entity.HasIndex(e => new { e.TenantId, e.Id }, "uq_projects_tenant_id_id").IsUnique();

            entity.HasIndex(e => new { e.TenantId, e.Key }, "uq_projects_tenant_key").IsUnique();

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.AccountId).HasColumnName("account_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("created_at");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.DisplayName)
                .HasMaxLength(1000)
                .HasColumnName("display_name");
            entity.Property(e => e.Key)
                .HasMaxLength(1000)
                .HasColumnName("key");
            entity.Property(e => e.Name)
                .HasMaxLength(200)
                .HasColumnName("name");
            entity.Property(e => e.ParentProjectId).HasColumnName("parent_project_id");
            entity.Property(e => e.ProjectLeadUserId).HasColumnName("project_lead_user_id");
            entity.Property(e => e.ProjectType)
                .HasMaxLength(30)
                .HasDefaultValueSql("'SOFTWARE'::character varying")
                .HasColumnName("project_type");
            entity.Property(e => e.Status)
                .HasMaxLength(30)
                .HasDefaultValueSql("'ACTIVE'::character varying")
                .HasColumnName("status");
            entity.Property(e => e.TenantId).HasColumnName("tenant_id");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.Account).WithMany(p => p.Projects)
                .HasPrincipalKey(p => new { p.TenantId, p.Id })
                .HasForeignKey(d => new { d.TenantId, d.AccountId })
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_projects_account_same_tenant");

            entity.HasOne(d => d.ProjectNavigation).WithMany(p => p.InverseProjectNavigation)
                .HasPrincipalKey(p => new { p.TenantId, p.Id })
                .HasForeignKey(d => new { d.TenantId, d.ParentProjectId })
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_projects_parent_same_tenant");
        });

        modelBuilder.Entity<ProjectAllocation>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("project_allocations_pkey");

            entity.ToTable("project_allocations");

            entity.HasIndex(e => new { e.TenantId, e.UserId, e.StartDate }, "ix_allocations_user");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.EndDate).HasColumnName("end_date");
            entity.Property(e => e.Percentage).HasColumnName("percentage");
            entity.Property(e => e.ProjectId).HasColumnName("project_id");
            entity.Property(e => e.StartDate).HasColumnName("start_date");
            entity.Property(e => e.TenantId).HasColumnName("tenant_id");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.Project).WithMany(p => p.ProjectAllocations)
                .HasForeignKey(d => d.ProjectId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("project_allocations_project_id_fkey");
        });

        modelBuilder.Entity<ProjectMember>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("project_members_pkey");

            entity.ToTable("project_members");

            entity.HasIndex(e => new { e.ProjectId, e.UserId }, "uq_project_members").IsUnique();

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("created_at");
            entity.Property(e => e.ProjectId).HasColumnName("project_id");
            entity.Property(e => e.Role)
                .HasMaxLength(50)
                .HasDefaultValueSql("'MEMBER'::character varying")
                .HasColumnName("role");
            entity.Property(e => e.TenantId).HasColumnName("tenant_id");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.Project).WithMany(p => p.ProjectMembers)
                .HasForeignKey(d => d.ProjectId)
                .HasConstraintName("fk_project_members_project");
        });

        modelBuilder.Entity<ProjectRepository>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("project_repositories_pkey");

            entity.ToTable("project_repositories");

            entity.HasIndex(e => e.GithubRepositoryId, "idx_project_repositories_github_repository_id");

            entity.HasIndex(e => e.ProjectId, "idx_project_repositories_project_id");

            entity.HasIndex(e => new { e.ProjectId, e.GithubRepositoryId }, "uq_project_repositories").IsUnique();

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("created_at");
            entity.Property(e => e.GithubRepositoryId).HasColumnName("github_repository_id");
            entity.Property(e => e.IsPrimary).HasColumnName("is_primary");
            entity.Property(e => e.ProjectId).HasColumnName("project_id");
            entity.Property(e => e.TenantId).HasColumnName("tenant_id");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.Project).WithMany(p => p.ProjectRepositories)
                .HasForeignKey(d => d.ProjectId)
                .HasConstraintName("fk_project_repositories_project");
        });

        modelBuilder.Entity<ProjectWorkflowRule>(entity =>
        {
            entity.HasKey(e => new { e.TenantId, e.ProjectId }).HasName("project_workflow_rules_pkey");

            entity.ToTable("project_workflow_rules");

            entity.Property(e => e.TenantId).HasColumnName("tenant_id");
            entity.Property(e => e.ProjectId).HasColumnName("project_id");
            entity.Property(e => e.Definition)
                .HasColumnType("jsonb")
                .HasColumnName("definition");
        });

        modelBuilder.Entity<Release>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("releases_pkey");

            entity.ToTable("releases");

            entity.HasIndex(e => e.ProjectId, "idx_releases_project_id");

            entity.HasIndex(e => new { e.ProjectId, e.Status }, "idx_releases_status");

            entity.HasIndex(e => new { e.ProjectId, e.Version }, "uq_releases_project_version").IsUnique();

            entity.HasIndex(e => new { e.TenantId, e.ProjectId, e.Id }, "uq_releases_scope").IsUnique();

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("created_at");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.Name)
                .HasMaxLength(200)
                .HasColumnName("name");
            entity.Property(e => e.ProjectId).HasColumnName("project_id");
            entity.Property(e => e.ReleaseDate).HasColumnName("release_date");
            entity.Property(e => e.StartDate).HasColumnName("start_date");
            entity.Property(e => e.Status)
                .HasMaxLength(30)
                .HasDefaultValueSql("'UNRELEASED'::character varying")
                .HasColumnName("status");
            entity.Property(e => e.TenantId).HasColumnName("tenant_id");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("updated_at");
            entity.Property(e => e.Version)
                .HasMaxLength(100)
                .HasColumnName("version");

            entity.HasOne(d => d.Project).WithMany(p => p.ReleaseProjects)
                .HasForeignKey(d => d.ProjectId)
                .HasConstraintName("fk_releases_project");

            entity.HasOne(d => d.ProjectNavigation).WithMany(p => p.ReleaseProjectNavigations)
                .HasPrincipalKey(p => new { p.TenantId, p.Id })
                .HasForeignKey(d => new { d.TenantId, d.ProjectId })
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_releases_tenant_project");
        });

        modelBuilder.Entity<RequestReplay>(entity =>
        {
            entity.HasKey(e => new { e.TenantId, e.UserId, e.Key }).HasName("request_replays_pkey");

            entity.ToTable("request_replays");

            entity.Property(e => e.TenantId).HasColumnName("tenant_id");
            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.Key)
                .HasMaxLength(128)
                .HasColumnName("key");
            entity.Property(e => e.CreatedAt).HasColumnName("created_at");
            entity.Property(e => e.Etag).HasColumnName("etag");
            entity.Property(e => e.Hash).HasColumnName("hash");
            entity.Property(e => e.IssueId).HasColumnName("issue_id");
            entity.Property(e => e.Location).HasColumnName("location");
            entity.Property(e => e.ResourceId).HasColumnName("resource_id");
            entity.Property(e => e.ResourceType).HasColumnName("resource_type");
            entity.Property(e => e.Response).HasColumnName("response");
            entity.Property(e => e.Status).HasColumnName("status");
        });

        modelBuilder.Entity<Sprint>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("sprints_pkey");

            entity.ToTable("sprints");

            entity.HasIndex(e => e.ProjectId, "idx_sprints_project_id");

            entity.HasIndex(e => new { e.ProjectId, e.Status }, "idx_sprints_status");

            entity.HasIndex(e => new { e.TenantId, e.BoardId, e.Status }, "ix_sprint_board");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.BoardId).HasColumnName("board_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("created_at");
            entity.Property(e => e.EndDate).HasColumnName("end_date");
            entity.Property(e => e.Goal).HasColumnName("goal");
            entity.Property(e => e.Name)
                .HasMaxLength(200)
                .HasColumnName("name");
            entity.Property(e => e.ProjectId).HasColumnName("project_id");
            entity.Property(e => e.StartDate).HasColumnName("start_date");
            entity.Property(e => e.Status)
                .HasMaxLength(30)
                .HasDefaultValueSql("'PLANNED'::character varying")
                .HasColumnName("status");
            entity.Property(e => e.TenantId).HasColumnName("tenant_id");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.Board).WithMany(p => p.Sprints)
                .HasForeignKey(d => d.BoardId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("sprints_board_id_fkey");

            entity.HasOne(d => d.Project).WithMany(p => p.SprintProjects)
                .HasForeignKey(d => d.ProjectId)
                .HasConstraintName("fk_sprints_project");

            entity.HasOne(d => d.ProjectNavigation).WithMany(p => p.SprintProjectNavigations)
                .HasPrincipalKey(p => new { p.TenantId, p.Id })
                .HasForeignKey(d => new { d.TenantId, d.ProjectId })
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_sprints_tenant_project");
        });

        modelBuilder.Entity<SprintIssue>(entity =>
        {
            entity.HasKey(e => new { e.SprintId, e.IssueId }).HasName("pk_sprint_issues");

            entity.ToTable("sprint_issues");

            entity.HasIndex(e => e.IssueId, "idx_sprint_issues_issue_id");

            entity.Property(e => e.SprintId).HasColumnName("sprint_id");
            entity.Property(e => e.IssueId).HasColumnName("issue_id");
            entity.Property(e => e.AddedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("added_at");

            entity.HasOne(d => d.Issue).WithMany(p => p.SprintIssues)
                .HasForeignKey(d => d.IssueId)
                .HasConstraintName("fk_sprint_issues_issue");

            entity.HasOne(d => d.Sprint).WithMany(p => p.SprintIssues)
                .HasForeignKey(d => d.SprintId)
                .HasConstraintName("fk_sprint_issues_sprint");
        });

        modelBuilder.Entity<TimesheetPeriod>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("timesheet_periods_pkey");

            entity.ToTable("timesheet_periods");

            entity.HasIndex(e => new { e.TenantId, e.Status, e.PeriodStart }, "ix_timesheet_periods_review");

            entity.HasIndex(e => new { e.TenantId, e.UserId, e.Id }, "timesheet_periods_tenant_id_user_id_id_key").IsUnique();

            entity.HasIndex(e => new { e.TenantId, e.UserId, e.PeriodStart }, "timesheet_periods_tenant_id_user_id_period_start_key").IsUnique();

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.ApprovedAt).HasColumnName("approved_at");
            entity.Property(e => e.ApprovedByUserId).HasColumnName("approved_by_user_id");
            entity.Property(e => e.ApproverUserId).HasColumnName("approver_user_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.PeriodEnd).HasColumnName("period_end");
            entity.Property(e => e.PeriodStart).HasColumnName("period_start");
            entity.Property(e => e.RejectionReason)
                .HasMaxLength(2000)
                .HasColumnName("rejection_reason");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValueSql("'DRAFT'::character varying")
                .HasColumnName("status");
            entity.Property(e => e.SubmittedAt).HasColumnName("submitted_at");
            entity.Property(e => e.TenantId).HasColumnName("tenant_id");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("updated_at");
            entity.Property(e => e.UserId).HasColumnName("user_id");
        });

        modelBuilder.Entity<UserWorkspacePreference>(entity =>
        {
            entity.HasKey(e => new { e.TenantId, e.UserId, e.Key }).HasName("user_workspace_preferences_pkey");

            entity.ToTable("user_workspace_preferences");

            entity.Property(e => e.TenantId).HasColumnName("tenant_id");
            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.Key)
                .HasMaxLength(160)
                .HasColumnName("key");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("updated_at");
            entity.Property(e => e.Value)
                .HasColumnType("jsonb")
                .HasColumnName("value");
        });

        modelBuilder.Entity<WorkLog>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("work_logs_pkey");

            entity.ToTable("work_logs");

            entity.HasIndex(e => new { e.TenantId, e.IssueId }, "ix_work_logs_issue");

            entity.HasIndex(e => e.PeriodId, "ix_work_logs_period");

            entity.HasIndex(e => new { e.TenantId, e.ProjectId, e.WorkDate }, "ix_work_logs_project_date");

            entity.HasIndex(e => new { e.TenantId, e.UserId, e.WorkDate }, "ix_work_logs_user_date");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.Billable).HasColumnName("billable");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.Description)
                .HasMaxLength(4000)
                .HasColumnName("description");
            entity.Property(e => e.DurationMinutes).HasColumnName("duration_minutes");
            entity.Property(e => e.EndTime).HasColumnName("end_time");
            entity.Property(e => e.IssueId).HasColumnName("issue_id");
            entity.Property(e => e.PeriodId).HasColumnName("period_id");
            entity.Property(e => e.ProjectId).HasColumnName("project_id");
            entity.Property(e => e.StartTime).HasColumnName("start_time");
            entity.Property(e => e.TenantId).HasColumnName("tenant_id");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("updated_at");
            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.WorkDate).HasColumnName("work_date");

            entity.HasOne(d => d.Project).WithMany(p => p.WorkLogs)
                .HasPrincipalKey(p => new { p.TenantId, p.Id })
                .HasForeignKey(d => new { d.TenantId, d.ProjectId })
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("work_logs_tenant_id_project_id_fkey");

            entity.HasOne(d => d.Issue).WithMany(p => p.WorkLogs)
                .HasPrincipalKey(p => new { p.TenantId, p.ProjectId, p.Id })
                .HasForeignKey(d => new { d.TenantId, d.ProjectId, d.IssueId })
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("work_logs_tenant_id_project_id_issue_id_fkey");

            entity.HasOne(d => d.TimesheetPeriod).WithMany(p => p.WorkLogs)
                .HasPrincipalKey(p => new { p.TenantId, p.UserId, p.Id })
                .HasForeignKey(d => new { d.TenantId, d.UserId, d.PeriodId })
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("work_logs_tenant_id_user_id_period_id_fkey");
        });

        modelBuilder.Entity<Workflow>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("workflows_pkey");

            entity.ToTable("workflows");

            entity.HasIndex(e => e.ProjectId, "idx_workflows_project_id");

            entity.HasIndex(e => new { e.TenantId, e.Code }, "uq_workflows_tenant_code").IsUnique();

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.Active)
                .HasDefaultValue(true)
                .HasColumnName("active");
            entity.Property(e => e.Code)
                .HasMaxLength(100)
                .HasColumnName("code");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("created_at");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.IsDefault).HasColumnName("is_default");
            entity.Property(e => e.Name)
                .HasMaxLength(200)
                .HasColumnName("name");
            entity.Property(e => e.ProjectId).HasColumnName("project_id");
            entity.Property(e => e.TenantId).HasColumnName("tenant_id");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.Project).WithMany(p => p.Workflows)
                .HasForeignKey(d => d.ProjectId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_workflows_project");
        });

        modelBuilder.Entity<WorkflowStatus>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("workflow_statuses_pkey");

            entity.ToTable("workflow_statuses");

            entity.HasIndex(e => e.WorkflowId, "idx_workflow_statuses_workflow_id");

            entity.HasIndex(e => new { e.WorkflowId, e.Code }, "uq_workflow_statuses_code").IsUnique();

            entity.HasIndex(e => new { e.WorkflowId, e.Position }, "uq_workflow_statuses_position").IsUnique();

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.Category)
                .HasMaxLength(30)
                .HasDefaultValueSql("'TODO'::character varying")
                .HasColumnName("category");
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .HasColumnName("code");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("created_at");
            entity.Property(e => e.IsFinal).HasColumnName("is_final");
            entity.Property(e => e.IsInitial).HasColumnName("is_initial");
            entity.Property(e => e.Name)
                .HasMaxLength(150)
                .HasColumnName("name");
            entity.Property(e => e.Position).HasColumnName("position");
            entity.Property(e => e.TenantId).HasColumnName("tenant_id");
            entity.Property(e => e.WorkflowId).HasColumnName("workflow_id");

            entity.HasOne(d => d.Workflow).WithMany(p => p.WorkflowStatuses)
                .HasForeignKey(d => d.WorkflowId)
                .HasConstraintName("fk_workflow_statuses_workflow");
        });

        modelBuilder.Entity<WorkflowTransition>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("workflow_transitions_pkey");

            entity.ToTable("workflow_transitions");

            entity.HasIndex(e => e.FromStatusId, "idx_workflow_transitions_from_status");

            entity.HasIndex(e => e.ToStatusId, "idx_workflow_transitions_to_status");

            entity.HasIndex(e => e.WorkflowId, "idx_workflow_transitions_workflow_id");

            entity.HasIndex(e => new { e.WorkflowId, e.Code }, "uq_workflow_transition_code").IsUnique();

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.Code)
                .HasMaxLength(100)
                .HasColumnName("code");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("created_at");
            entity.Property(e => e.FromStatusId).HasColumnName("from_status_id");
            entity.Property(e => e.Name)
                .HasMaxLength(200)
                .HasColumnName("name");
            entity.Property(e => e.RequiresPermission)
                .HasMaxLength(150)
                .HasColumnName("requires_permission");
            entity.Property(e => e.TenantId).HasColumnName("tenant_id");
            entity.Property(e => e.ToStatusId).HasColumnName("to_status_id");
            entity.Property(e => e.WorkflowId).HasColumnName("workflow_id");

            entity.HasOne(d => d.FromStatus).WithMany(p => p.WorkflowTransitionFromStatuses)
                .HasForeignKey(d => d.FromStatusId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_workflow_transitions_from_status");

            entity.HasOne(d => d.ToStatus).WithMany(p => p.WorkflowTransitionToStatuses)
                .HasForeignKey(d => d.ToStatusId)
                .HasConstraintName("fk_workflow_transitions_to_status");

            entity.HasOne(d => d.Workflow).WithMany(p => p.WorkflowTransitions)
                .HasForeignKey(d => d.WorkflowId)
                .HasConstraintName("fk_workflow_transitions_workflow");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
