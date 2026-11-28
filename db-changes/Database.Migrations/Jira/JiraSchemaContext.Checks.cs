using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace AIWorkHub.Database.Migrations.Jira;

public partial class JiraSchemaContext
{
    partial void OnModelCreatingPartial(ModelBuilder modelBuilder)
    {
        // Keep UNIQUE constraints as named alternate keys, not standalone indexes.
        AddUniqueConstraint(modelBuilder, "accounts", "uq_accounts_tenant_id_id", ["tenant_id", "id"]);
        AddUniqueConstraint(modelBuilder, "board_columns", "uq_board_columns_position", ["board_id", "position"]);
        AddUniqueConstraint(modelBuilder, "board_columns", "uq_board_columns_status", ["board_id", "status_code"]);
        AddUniqueConstraint(modelBuilder, "components", "uq_components_project_name", ["project_id", "name"]);
        AddUniqueConstraint(modelBuilder, "issue_labels", "uq_issue_labels", ["issue_id", "label"]);
        AddUniqueConstraint(modelBuilder, "issues", "uq_issues_issue_key", ["issue_key"]);
        AddUniqueConstraint(modelBuilder, "issues", "uq_issues_project_issue_number", ["project_id", "issue_number"]);
        AddUniqueConstraint(modelBuilder, "issues", "uq_issues_worklog_scope", ["tenant_id", "project_id", "id"]);
        AddUniqueConstraint(modelBuilder, "project_members", "uq_project_members", ["project_id", "user_id"]);
        AddUniqueConstraint(modelBuilder, "project_repositories", "uq_project_repositories", ["project_id", "github_repository_id"]);
        AddUniqueConstraint(modelBuilder, "projects", "uq_projects_tenant_id_id", ["tenant_id", "id"]);
        AddUniqueConstraint(modelBuilder, "projects", "uq_projects_tenant_key", ["tenant_id", "key"]);
        AddUniqueConstraint(modelBuilder, "releases", "uq_releases_project_version", ["project_id", "version"]);
        AddUniqueConstraint(modelBuilder, "timesheet_periods", "timesheet_periods_tenant_id_user_id_id_key", ["tenant_id", "user_id", "id"]);
        AddUniqueConstraint(modelBuilder, "timesheet_periods", "timesheet_periods_tenant_id_user_id_period_start_key", ["tenant_id", "user_id", "period_start"]);
        AddUniqueConstraint(modelBuilder, "workflow_statuses", "uq_workflow_statuses_code", ["workflow_id", "code"]);
        AddUniqueConstraint(modelBuilder, "workflow_statuses", "uq_workflow_statuses_position", ["workflow_id", "position"]);
        AddUniqueConstraint(modelBuilder, "workflow_transitions", "uq_workflow_transition_code", ["workflow_id", "code"]);
        AddUniqueConstraint(modelBuilder, "workflows", "uq_workflows_tenant_code", ["tenant_id", "code"]);

        // Reverse engineering omits CLR-default SQL defaults; retain all database defaults.
        AddDefault(modelBuilder, "accounts", "created_at", "now()");
        AddDefault(modelBuilder, "accounts", "status", "'ACTIVE'::character varying");
        AddDefault(modelBuilder, "accounts", "updated_at", "now()");
        AddDefault(modelBuilder, "board_columns", "created_at", "CURRENT_TIMESTAMP");
        AddDefault(modelBuilder, "boards", "board_type", "'SCRUM'::character varying");
        AddDefault(modelBuilder, "boards", "created_at", "CURRENT_TIMESTAMP");
        AddDefault(modelBuilder, "boards", "filter_definition", "'{}'::jsonb");
        AddDefault(modelBuilder, "boards", "updated_at", "CURRENT_TIMESTAMP");
        AddDefault(modelBuilder, "components", "created_at", "CURRENT_TIMESTAMP");
        AddDefault(modelBuilder, "components", "updated_at", "CURRENT_TIMESTAMP");
        AddDefault(modelBuilder, "employee_onboarding_requests", "revision", "1");
        AddDefault(modelBuilder, "employee_onboarding_requests", "status", "'SUBMITTED'::text");
        AddDefault(modelBuilder, "issue_assignees", "assigned_at", "CURRENT_TIMESTAMP");
        AddDefault(modelBuilder, "issue_attachments", "created_at", "CURRENT_TIMESTAMP");
        AddDefault(modelBuilder, "issue_comments", "created_at", "CURRENT_TIMESTAMP");
        AddDefault(modelBuilder, "issue_comments", "updated_at", "CURRENT_TIMESTAMP");
        AddDefault(modelBuilder, "issue_history", "created_at", "CURRENT_TIMESTAMP");
        AddDefault(modelBuilder, "issue_labels", "created_at", "CURRENT_TIMESTAMP");
        AddDefault(modelBuilder, "issue_links", "created_at", "CURRENT_TIMESTAMP");
        AddDefault(modelBuilder, "issues", "backlog_order", "0");
        AddDefault(modelBuilder, "issues", "created_at", "CURRENT_TIMESTAMP");
        AddDefault(modelBuilder, "issues", "is_deleted", "false");
        AddDefault(modelBuilder, "issues", "issue_type", "'TASK'::character varying");
        AddDefault(modelBuilder, "issues", "logged_time_minutes", "0");
        AddDefault(modelBuilder, "issues", "original_estimate_minutes", "0");
        AddDefault(modelBuilder, "issues", "priority", "'MEDIUM'::character varying");
        AddDefault(modelBuilder, "issues", "remaining_estimate_minutes", "0");
        AddDefault(modelBuilder, "issues", "status_code", "'TODO'::character varying");
        AddDefault(modelBuilder, "issues", "updated_at", "CURRENT_TIMESTAMP");
        AddDefault(modelBuilder, "outbox_messages", "attempt_count", "0");
        AddDefault(modelBuilder, "project_allocations", "created_at", "now()");
        AddDefault(modelBuilder, "project_members", "created_at", "CURRENT_TIMESTAMP");
        AddDefault(modelBuilder, "project_members", "role", "'MEMBER'::character varying");
        AddDefault(modelBuilder, "project_repositories", "created_at", "CURRENT_TIMESTAMP");
        AddDefault(modelBuilder, "project_repositories", "is_primary", "false");
        AddDefault(modelBuilder, "project_repositories", "updated_at", "CURRENT_TIMESTAMP");
        AddDefault(modelBuilder, "projects", "created_at", "CURRENT_TIMESTAMP");
        AddDefault(modelBuilder, "projects", "project_type", "'SOFTWARE'::character varying");
        AddDefault(modelBuilder, "projects", "status", "'ACTIVE'::character varying");
        AddDefault(modelBuilder, "projects", "updated_at", "CURRENT_TIMESTAMP");
        AddDefault(modelBuilder, "releases", "created_at", "CURRENT_TIMESTAMP");
        AddDefault(modelBuilder, "releases", "status", "'UNRELEASED'::character varying");
        AddDefault(modelBuilder, "releases", "updated_at", "CURRENT_TIMESTAMP");
        AddDefault(modelBuilder, "sprint_issues", "added_at", "CURRENT_TIMESTAMP");
        AddDefault(modelBuilder, "sprints", "created_at", "CURRENT_TIMESTAMP");
        AddDefault(modelBuilder, "sprints", "status", "'PLANNED'::character varying");
        AddDefault(modelBuilder, "sprints", "updated_at", "CURRENT_TIMESTAMP");
        AddDefault(modelBuilder, "timesheet_periods", "created_at", "now()");
        AddDefault(modelBuilder, "timesheet_periods", "status", "'DRAFT'::character varying");
        AddDefault(modelBuilder, "timesheet_periods", "updated_at", "now()");
        AddDefault(modelBuilder, "user_workspace_preferences", "updated_at", "CURRENT_TIMESTAMP");
        AddDefault(modelBuilder, "work_logs", "billable", "false");
        AddDefault(modelBuilder, "work_logs", "created_at", "now()");
        AddDefault(modelBuilder, "work_logs", "updated_at", "now()");
        AddDefault(modelBuilder, "workflow_statuses", "category", "'TODO'::character varying");
        AddDefault(modelBuilder, "workflow_statuses", "created_at", "CURRENT_TIMESTAMP");
        AddDefault(modelBuilder, "workflow_statuses", "is_final", "false");
        AddDefault(modelBuilder, "workflow_statuses", "is_initial", "false");
        AddDefault(modelBuilder, "workflow_transitions", "created_at", "CURRENT_TIMESTAMP");
        AddDefault(modelBuilder, "workflows", "active", "true");
        AddDefault(modelBuilder, "workflows", "created_at", "CURRENT_TIMESTAMP");
        AddDefault(modelBuilder, "workflows", "is_default", "false");
        AddDefault(modelBuilder, "workflows", "updated_at", "CURRENT_TIMESTAMP");

        AddCheck(modelBuilder, "accounts", "accounts_name_check", "(length(btrim((name)::text)) > 0)");
        AddCheck(modelBuilder, "accounts", "ck_accounts_status", "status IN ('ACTIVE', 'ARCHIVED')");
        AddCheck(modelBuilder, "boards", "ck_boards_type", "board_type IN ('SCRUM', 'KANBAN')");
        AddCheck(modelBuilder, "employee_onboarding_requests", "employee_onboarding_requests_check", "((status = 'COMPLETED'::text) = (employee_id IS NOT NULL))");
        AddCheck(modelBuilder, "employee_onboarding_requests", "employee_onboarding_requests_status_check", "(status = ANY (ARRAY['SUBMITTED'::text, 'APPROVED'::text, 'REJECTED'::text, 'COMPLETED'::text]))");
        AddCheck(modelBuilder, "issue_file_objects", "issue_file_objects_size_check", "((size > 0) AND (size <= 10485760))");
        AddCheck(modelBuilder, "issue_links", "ck_issue_links_not_self", "(source_issue_id <> target_issue_id)");
        AddCheck(modelBuilder, "issue_links", "ck_issue_links_type", "link_type IN ('BLOCKS', 'IS_BLOCKED_BY', 'DUPLICATES', 'IS_DUPLICATED_BY', 'RELATES_TO')");
        AddCheck(modelBuilder, "issue_releases", "issue_releases_kind_check", "kind IN ('FIX', 'AFFECTS')");
        AddCheck(modelBuilder, "issues", "ck_issues_priority", "priority IN ('LOWEST', 'LOW', 'MEDIUM', 'HIGH', 'HIGHEST')");
        AddCheck(modelBuilder, "issues", "ck_issues_status", "status_code IN ('TODO', 'IN_PROGRESS', 'CODE_REVIEW', 'TESTING', 'BLOCKED', 'DONE', 'CANCELLED')");
        AddCheck(modelBuilder, "issues", "ck_issues_story_points", "((story_points IS NULL) OR (story_points >= (0)::numeric))");
        AddCheck(modelBuilder, "issues", "ck_issues_type", "issue_type IN ('EPIC', 'STORY', 'TASK', 'BUG', 'SUBTASK')");
        AddCheck(modelBuilder, "issues", "issues_logged_time_minutes_check", "(logged_time_minutes >= 0)");
        AddCheck(modelBuilder, "issues", "issues_original_estimate_minutes_check", "(original_estimate_minutes >= 0)");
        AddCheck(modelBuilder, "issues", "issues_remaining_estimate_minutes_check", "(remaining_estimate_minutes >= 0)");
        AddCheck(modelBuilder, "project_allocations", "project_allocations_check", "((end_date IS NULL) OR (end_date >= start_date))");
        AddCheck(modelBuilder, "project_allocations", "project_allocations_percentage_check", "((percentage >= 1) AND (percentage <= 100))");
        AddCheck(modelBuilder, "project_allocations", "project_allocations_user_id_check", "(user_id > 0)");
        AddCheck(modelBuilder, "project_members", "ck_project_members_role", "role IN ('ADMIN', 'LEAD', 'MEMBER', 'VIEWER', 'DEVELOPER')");
        AddCheck(modelBuilder, "projects", "ck_projects_not_self_parent", "((parent_project_id IS NULL) OR (parent_project_id <> id))");
        AddCheck(modelBuilder, "projects", "ck_projects_status", "status IN ('ACTIVE', 'ARCHIVED', 'DISABLED')");
        AddCheck(modelBuilder, "projects", "ck_projects_type", "project_type IN ('SOFTWARE', 'SERVICE', 'BUSINESS', 'BANKING')");
        AddCheck(modelBuilder, "releases", "ck_releases_dates", "((release_date IS NULL) OR (start_date IS NULL) OR (release_date >= start_date))");
        AddCheck(modelBuilder, "releases", "ck_releases_status", "status IN ('UNRELEASED', 'RELEASED', 'ARCHIVED')");
        AddCheck(modelBuilder, "sprints", "ck_sprints_dates", "((end_date IS NULL) OR (start_date IS NULL) OR (end_date >= start_date))");
        AddCheck(modelBuilder, "sprints", "ck_sprints_status", "status IN ('PLANNED', 'ACTIVE', 'COMPLETED', 'CANCELLED')");
        AddCheck(modelBuilder, "timesheet_periods", "timesheet_periods_check", "((period_end = (period_start + 6)) AND (EXTRACT(isodow FROM period_start) = (1)::numeric))");
        AddCheck(modelBuilder, "timesheet_periods", "timesheet_periods_status_check", "status IN ('DRAFT', 'SUBMITTED', 'APPROVED', 'REJECTED')");
        AddCheck(modelBuilder, "work_logs", "ck_work_log_times", "(((start_time IS NULL) AND (end_time IS NULL)) OR ((start_time IS NOT NULL) AND (end_time IS NOT NULL) AND (end_time > start_time) AND (EXTRACT(second FROM start_time) = (0)::numeric) AND (EXTRACT(second FROM end_time) = (0)::numeric) AND ((duration_minutes)::numeric = (EXTRACT(epoch FROM (end_time - start_time)) / (60)::numeric))))");
        AddCheck(modelBuilder, "work_logs", "work_logs_duration_minutes_check", "((duration_minutes >= 1) AND (duration_minutes <= 1440))");
        AddCheck(modelBuilder, "workflow_statuses", "ck_workflow_statuses_category", "category IN ('TODO', 'IN_PROGRESS', 'DONE')");
        AddCheck(modelBuilder, "workflow_transitions", "ck_workflow_transition_not_same", "((from_status_id IS NULL) OR (from_status_id <> to_status_id))");
    }

    private static void AddCheck(ModelBuilder builder, string table, string name, string expression)
    {
        var entity = builder.Model.GetEntityTypes().Single(e => e.GetTableName() == table);
        builder.Entity(entity.Name).ToTable(table, t => t.HasCheckConstraint(name, expression));
    }
    private static void AddDefault(ModelBuilder builder, string table, string column, string expression)
    {
        var entity = builder.Model.GetEntityTypes().Single(e => e.GetTableName() == table);
        var property = entity.GetProperties().Single(p => p.GetColumnName(StoreObjectIdentifier.Table(table, null)) == column);
        property.SetDefaultValue(null);
        property.SetDefaultValueSql(expression);
    }

    private static void AddUniqueConstraint(ModelBuilder builder, string table, string name, string[] columns)
    {
        var entity = builder.Model.GetEntityTypes().Single(e => e.GetTableName() == table);
        var store = StoreObjectIdentifier.Table(table, null);
        var properties = columns.Select(column => entity.GetProperties().Single(p => p.GetColumnName(store) == column).Name).ToArray();
        var index = entity.GetIndexes().SingleOrDefault(i => i.GetDatabaseName() == name);
        if (index is not null) entity.RemoveIndex(index);
        builder.Entity(entity.Name).HasAlternateKey(properties).HasName(name);
    }

}
