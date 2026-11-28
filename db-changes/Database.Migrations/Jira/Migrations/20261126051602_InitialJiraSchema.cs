using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace AIWorkHub.Database.Migrations.Jira.Migrations
{
    /// <inheritdoc />
    public partial class InitialJiraSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "accounts",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    tenant_id = table.Column<long>(type: "bigint", nullable: false),
                    name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false, defaultValueSql: "'ACTIVE'::character varying")
                },
                constraints: table =>
                {
                    table.PrimaryKey("accounts_pkey", x => x.id);
                    table.UniqueConstraint("uq_accounts_tenant_id_id", x => new { x.tenant_id, x.id });
                    table.CheckConstraint("accounts_name_check", "(length(btrim((name)::text)) > 0)");
                    table.CheckConstraint("ck_accounts_status", "status IN ('ACTIVE', 'ARCHIVED')");
                });

            migrationBuilder.CreateTable(
                name: "issue_activity",
                columns: table => new
                {
                    event_id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<long>(type: "bigint", nullable: false),
                    entity_type = table.Column<string>(type: "text", nullable: false),
                    entity_id = table.Column<long>(type: "bigint", nullable: false),
                    project_id = table.Column<long>(type: "bigint", nullable: true),
                    actor_user_id = table.Column<long>(type: "bigint", nullable: false),
                    action = table.Column<string>(type: "text", nullable: false),
                    old_values = table.Column<string>(type: "text", nullable: true),
                    new_values = table.Column<string>(type: "text", nullable: true),
                    occurred_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("issue_activity_pkey", x => x.event_id);
                });

            migrationBuilder.CreateTable(
                name: "issue_file_objects",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<long>(type: "bigint", nullable: false),
                    issue_id = table.Column<long>(type: "bigint", nullable: false),
                    author_user_id = table.Column<long>(type: "bigint", nullable: false),
                    name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    size = table.Column<long>(type: "bigint", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("issue_file_objects_pkey", x => x.id);
                    table.CheckConstraint("issue_file_objects_size_check", "((size > 0) AND (size <= 10485760))");
                });

            migrationBuilder.CreateTable(
                name: "issue_watchers",
                columns: table => new
                {
                    tenant_id = table.Column<long>(type: "bigint", nullable: false),
                    issue_id = table.Column<long>(type: "bigint", nullable: false),
                    user_id = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("issue_watchers_pkey", x => new { x.tenant_id, x.issue_id, x.user_id });
                });

            migrationBuilder.CreateTable(
                name: "outbox_messages",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    event_id = table.Column<Guid>(type: "uuid", nullable: false),
                    event_type = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    topic = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    payload = table.Column<string>(type: "jsonb", nullable: false),
                    occurred_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    processed_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    attempt_count = table.Column<int>(type: "integer", nullable: false, defaultValueSql: "0"),
                    last_error = table.Column<string>(type: "text", nullable: true),
                    next_attempt_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    locked_until = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    locked_by = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("outbox_messages_pkey", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "project_workflow_rules",
                columns: table => new
                {
                    tenant_id = table.Column<long>(type: "bigint", nullable: false),
                    project_id = table.Column<long>(type: "bigint", nullable: false),
                    definition = table.Column<string>(type: "jsonb", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("project_workflow_rules_pkey", x => new { x.tenant_id, x.project_id });
                });

            migrationBuilder.CreateTable(
                name: "request_replays",
                columns: table => new
                {
                    tenant_id = table.Column<long>(type: "bigint", nullable: false),
                    user_id = table.Column<long>(type: "bigint", nullable: false),
                    key = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    hash = table.Column<string>(type: "text", nullable: false),
                    status = table.Column<int>(type: "integer", nullable: false),
                    response = table.Column<string>(type: "text", nullable: false),
                    etag = table.Column<string>(type: "text", nullable: true),
                    location = table.Column<string>(type: "text", nullable: true),
                    issue_id = table.Column<long>(type: "bigint", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    resource_type = table.Column<string>(type: "text", nullable: true),
                    resource_id = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("request_replays_pkey", x => new { x.tenant_id, x.user_id, x.key });
                });

            migrationBuilder.CreateTable(
                name: "timesheet_periods",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    tenant_id = table.Column<long>(type: "bigint", nullable: false),
                    user_id = table.Column<long>(type: "bigint", nullable: false),
                    period_start = table.Column<DateOnly>(type: "date", nullable: false),
                    period_end = table.Column<DateOnly>(type: "date", nullable: false),
                    status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, defaultValueSql: "'DRAFT'::character varying"),
                    submitted_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    approver_user_id = table.Column<long>(type: "bigint", nullable: true),
                    approved_by_user_id = table.Column<long>(type: "bigint", nullable: true),
                    approved_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    rejection_reason = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("timesheet_periods_pkey", x => x.id);
                    table.UniqueConstraint("timesheet_periods_tenant_id_user_id_id_key", x => new { x.tenant_id, x.user_id, x.id });
                    table.UniqueConstraint("timesheet_periods_tenant_id_user_id_period_start_key", x => new { x.tenant_id, x.user_id, x.period_start });
                    table.CheckConstraint("timesheet_periods_check", "((period_end = (period_start + 6)) AND (EXTRACT(isodow FROM period_start) = (1)::numeric))");
                    table.CheckConstraint("timesheet_periods_status_check", "status IN ('DRAFT', 'SUBMITTED', 'APPROVED', 'REJECTED')");
                });

            migrationBuilder.CreateTable(
                name: "user_workspace_preferences",
                columns: table => new
                {
                    tenant_id = table.Column<long>(type: "bigint", nullable: false),
                    user_id = table.Column<long>(type: "bigint", nullable: false),
                    key = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    value = table.Column<string>(type: "jsonb", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("user_workspace_preferences_pkey", x => new { x.tenant_id, x.user_id, x.key });
                });

            migrationBuilder.CreateTable(
                name: "projects",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    tenant_id = table.Column<long>(type: "bigint", nullable: false),
                    key = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    description = table.Column<string>(type: "text", nullable: true),
                    project_type = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false, defaultValueSql: "'SOFTWARE'::character varying"),
                    status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false, defaultValueSql: "'ACTIVE'::character varying"),
                    project_lead_user_id = table.Column<long>(type: "bigint", nullable: true),
                    parent_project_id = table.Column<long>(type: "bigint", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    account_id = table.Column<long>(type: "bigint", nullable: false),
                    display_name = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("projects_pkey", x => x.id);
                    table.UniqueConstraint("uq_projects_tenant_id_id", x => new { x.tenant_id, x.id });
                    table.UniqueConstraint("uq_projects_tenant_key", x => new { x.tenant_id, x.key });
                    table.CheckConstraint("ck_projects_not_self_parent", "((parent_project_id IS NULL) OR (parent_project_id <> id))");
                    table.CheckConstraint("ck_projects_status", "status IN ('ACTIVE', 'ARCHIVED', 'DISABLED')");
                    table.CheckConstraint("ck_projects_type", "project_type IN ('SOFTWARE', 'SERVICE', 'BUSINESS', 'BANKING')");
                    table.ForeignKey(
                        name: "fk_projects_account_same_tenant",
                        columns: x => new { x.tenant_id, x.account_id },
                        principalTable: "accounts",
                        principalColumns: new[] { "tenant_id", "id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_projects_parent_same_tenant",
                        columns: x => new { x.tenant_id, x.parent_project_id },
                        principalTable: "projects",
                        principalColumns: new[] { "tenant_id", "id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "notifications",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    event_id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<long>(type: "bigint", nullable: false),
                    recipient_user_id = table.Column<long>(type: "bigint", nullable: false),
                    actor_user_id = table.Column<long>(type: "bigint", nullable: false),
                    issue_id = table.Column<long>(type: "bigint", nullable: false),
                    kind = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    read_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    timesheet_period_id = table.Column<long>(type: "bigint", nullable: true),
                    reason = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("notifications_pkey", x => x.id);
                    table.ForeignKey(
                        name: "notifications_timesheet_period_id_fkey",
                        column: x => x.timesheet_period_id,
                        principalTable: "timesheet_periods",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "boards",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    tenant_id = table.Column<long>(type: "bigint", nullable: false),
                    project_id = table.Column<long>(type: "bigint", nullable: false),
                    name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    board_type = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false, defaultValueSql: "'SCRUM'::character varying"),
                    filter_definition = table.Column<string>(type: "jsonb", nullable: false, defaultValueSql: "'{}'::jsonb"),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("boards_pkey", x => x.id);
                    table.CheckConstraint("ck_boards_type", "board_type IN ('SCRUM', 'KANBAN')");
                    table.ForeignKey(
                        name: "fk_boards_project",
                        column: x => x.project_id,
                        principalTable: "projects",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "components",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    tenant_id = table.Column<long>(type: "bigint", nullable: false),
                    project_id = table.Column<long>(type: "bigint", nullable: false),
                    name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    description = table.Column<string>(type: "text", nullable: true),
                    lead_user_id = table.Column<long>(type: "bigint", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("components_pkey", x => x.id);
                    table.UniqueConstraint("uq_components_project_name", x => new { x.project_id, x.name });
                    table.ForeignKey(
                        name: "fk_components_project",
                        column: x => x.project_id,
                        principalTable: "projects",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_components_tenant_project",
                        columns: x => new { x.tenant_id, x.project_id },
                        principalTable: "projects",
                        principalColumns: new[] { "tenant_id", "id" });
                });

            migrationBuilder.CreateTable(
                name: "project_allocations",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    tenant_id = table.Column<long>(type: "bigint", nullable: false),
                    project_id = table.Column<long>(type: "bigint", nullable: false),
                    user_id = table.Column<long>(type: "bigint", nullable: false),
                    percentage = table.Column<int>(type: "integer", nullable: false),
                    start_date = table.Column<DateOnly>(type: "date", nullable: false),
                    end_date = table.Column<DateOnly>(type: "date", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("project_allocations_pkey", x => x.id);
                    table.CheckConstraint("project_allocations_check", "((end_date IS NULL) OR (end_date >= start_date))");
                    table.CheckConstraint("project_allocations_percentage_check", "((percentage >= 1) AND (percentage <= 100))");
                    table.CheckConstraint("project_allocations_user_id_check", "(user_id > 0)");
                    table.ForeignKey(
                        name: "project_allocations_project_id_fkey",
                        column: x => x.project_id,
                        principalTable: "projects",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "project_members",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    tenant_id = table.Column<long>(type: "bigint", nullable: false),
                    project_id = table.Column<long>(type: "bigint", nullable: false),
                    user_id = table.Column<long>(type: "bigint", nullable: false),
                    role = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false, defaultValueSql: "'MEMBER'::character varying"),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("project_members_pkey", x => x.id);
                    table.UniqueConstraint("uq_project_members", x => new { x.project_id, x.user_id });
                    table.CheckConstraint("ck_project_members_role", "role IN ('ADMIN', 'LEAD', 'MEMBER', 'VIEWER', 'DEVELOPER')");
                    table.ForeignKey(
                        name: "fk_project_members_project",
                        column: x => x.project_id,
                        principalTable: "projects",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "project_repositories",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    tenant_id = table.Column<long>(type: "bigint", nullable: false),
                    project_id = table.Column<long>(type: "bigint", nullable: false),
                    github_repository_id = table.Column<long>(type: "bigint", nullable: false),
                    is_primary = table.Column<bool>(type: "boolean", nullable: false, defaultValueSql: "false"),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("project_repositories_pkey", x => x.id);
                    table.UniqueConstraint("uq_project_repositories", x => new { x.project_id, x.github_repository_id });
                    table.ForeignKey(
                        name: "fk_project_repositories_project",
                        column: x => x.project_id,
                        principalTable: "projects",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "releases",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    tenant_id = table.Column<long>(type: "bigint", nullable: false),
                    project_id = table.Column<long>(type: "bigint", nullable: false),
                    name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    version = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    description = table.Column<string>(type: "text", nullable: true),
                    status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false, defaultValueSql: "'UNRELEASED'::character varying"),
                    start_date = table.Column<DateOnly>(type: "date", nullable: true),
                    release_date = table.Column<DateOnly>(type: "date", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("releases_pkey", x => x.id);
                    table.UniqueConstraint("AK_releases_tenant_id_project_id_id", x => new { x.tenant_id, x.project_id, x.id });
                    table.UniqueConstraint("uq_releases_project_version", x => new { x.project_id, x.version });
                    table.CheckConstraint("ck_releases_dates", "((release_date IS NULL) OR (start_date IS NULL) OR (release_date >= start_date))");
                    table.CheckConstraint("ck_releases_status", "status IN ('UNRELEASED', 'RELEASED', 'ARCHIVED')");
                    table.ForeignKey(
                        name: "fk_releases_project",
                        column: x => x.project_id,
                        principalTable: "projects",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_releases_tenant_project",
                        columns: x => new { x.tenant_id, x.project_id },
                        principalTable: "projects",
                        principalColumns: new[] { "tenant_id", "id" });
                });

            migrationBuilder.CreateTable(
                name: "workflows",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    tenant_id = table.Column<long>(type: "bigint", nullable: false),
                    project_id = table.Column<long>(type: "bigint", nullable: true),
                    code = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    description = table.Column<string>(type: "text", nullable: true),
                    is_default = table.Column<bool>(type: "boolean", nullable: false, defaultValueSql: "false"),
                    active = table.Column<bool>(type: "boolean", nullable: false, defaultValueSql: "true"),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("workflows_pkey", x => x.id);
                    table.UniqueConstraint("uq_workflows_tenant_code", x => new { x.tenant_id, x.code });
                    table.ForeignKey(
                        name: "fk_workflows_project",
                        column: x => x.project_id,
                        principalTable: "projects",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "board_columns",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    board_id = table.Column<long>(type: "bigint", nullable: false),
                    name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    status_code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    position = table.Column<int>(type: "integer", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("board_columns_pkey", x => x.id);
                    table.UniqueConstraint("uq_board_columns_position", x => new { x.board_id, x.position });
                    table.UniqueConstraint("uq_board_columns_status", x => new { x.board_id, x.status_code });
                    table.ForeignKey(
                        name: "fk_board_columns_board",
                        column: x => x.board_id,
                        principalTable: "boards",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "sprints",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    tenant_id = table.Column<long>(type: "bigint", nullable: false),
                    project_id = table.Column<long>(type: "bigint", nullable: false),
                    name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    goal = table.Column<string>(type: "text", nullable: true),
                    status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false, defaultValueSql: "'PLANNED'::character varying"),
                    start_date = table.Column<DateOnly>(type: "date", nullable: true),
                    end_date = table.Column<DateOnly>(type: "date", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    board_id = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("sprints_pkey", x => x.id);
                    table.CheckConstraint("ck_sprints_dates", "((end_date IS NULL) OR (start_date IS NULL) OR (end_date >= start_date))");
                    table.CheckConstraint("ck_sprints_status", "status IN ('PLANNED', 'ACTIVE', 'COMPLETED', 'CANCELLED')");
                    table.ForeignKey(
                        name: "fk_sprints_project",
                        column: x => x.project_id,
                        principalTable: "projects",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_sprints_tenant_project",
                        columns: x => new { x.tenant_id, x.project_id },
                        principalTable: "projects",
                        principalColumns: new[] { "tenant_id", "id" });
                    table.ForeignKey(
                        name: "sprints_board_id_fkey",
                        column: x => x.board_id,
                        principalTable: "boards",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "issues",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    tenant_id = table.Column<long>(type: "bigint", nullable: false),
                    project_id = table.Column<long>(type: "bigint", nullable: false),
                    issue_number = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    issue_key = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    issue_type = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false, defaultValueSql: "'TASK'::character varying"),
                    summary = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    description = table.Column<string>(type: "text", nullable: true),
                    status_code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false, defaultValueSql: "'TODO'::character varying"),
                    priority = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false, defaultValueSql: "'MEDIUM'::character varying"),
                    reporter_user_id = table.Column<long>(type: "bigint", nullable: false),
                    assignee_user_id = table.Column<long>(type: "bigint", nullable: true),
                    parent_issue_id = table.Column<long>(type: "bigint", nullable: true),
                    component_id = table.Column<long>(type: "bigint", nullable: true),
                    story_points = table.Column<decimal>(type: "numeric(8,2)", precision: 8, scale: 2, nullable: true),
                    due_date = table.Column<DateOnly>(type: "date", nullable: true),
                    resolved_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValueSql: "false"),
                    deleted_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    deleted_by_user_id = table.Column<long>(type: "bigint", nullable: true),
                    original_estimate_minutes = table.Column<int>(type: "integer", nullable: false, defaultValueSql: "0"),
                    remaining_estimate_minutes = table.Column<int>(type: "integer", nullable: false, defaultValueSql: "0"),
                    logged_time_minutes = table.Column<long>(type: "bigint", nullable: false, defaultValueSql: "0"),
                    backlog_order = table.Column<long>(type: "bigint", nullable: false, defaultValueSql: "0")
                },
                constraints: table =>
                {
                    table.PrimaryKey("issues_pkey", x => x.id);
                    table.UniqueConstraint("AK_issues_tenant_id_id", x => new { x.tenant_id, x.id });
                    table.UniqueConstraint("uq_issues_issue_key", x => x.issue_key);
                    table.UniqueConstraint("uq_issues_project_issue_number", x => new { x.project_id, x.issue_number });
                    table.UniqueConstraint("uq_issues_worklog_scope", x => new { x.tenant_id, x.project_id, x.id });
                    table.CheckConstraint("ck_issues_priority", "priority IN ('LOWEST', 'LOW', 'MEDIUM', 'HIGH', 'HIGHEST')");
                    table.CheckConstraint("ck_issues_status", "status_code IN ('TODO', 'IN_PROGRESS', 'CODE_REVIEW', 'TESTING', 'BLOCKED', 'DONE', 'CANCELLED')");
                    table.CheckConstraint("ck_issues_story_points", "((story_points IS NULL) OR (story_points >= (0)::numeric))");
                    table.CheckConstraint("ck_issues_type", "issue_type IN ('EPIC', 'STORY', 'TASK', 'BUG', 'SUBTASK')");
                    table.CheckConstraint("issues_logged_time_minutes_check", "(logged_time_minutes >= 0)");
                    table.CheckConstraint("issues_original_estimate_minutes_check", "(original_estimate_minutes >= 0)");
                    table.CheckConstraint("issues_remaining_estimate_minutes_check", "(remaining_estimate_minutes >= 0)");
                    table.ForeignKey(
                        name: "fk_issues_component",
                        column: x => x.component_id,
                        principalTable: "components",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "fk_issues_parent",
                        column: x => x.parent_issue_id,
                        principalTable: "issues",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "fk_issues_project",
                        column: x => x.project_id,
                        principalTable: "projects",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "workflow_statuses",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    tenant_id = table.Column<long>(type: "bigint", nullable: false),
                    workflow_id = table.Column<long>(type: "bigint", nullable: false),
                    code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    category = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false, defaultValueSql: "'TODO'::character varying"),
                    position = table.Column<int>(type: "integer", nullable: false),
                    is_initial = table.Column<bool>(type: "boolean", nullable: false, defaultValueSql: "false"),
                    is_final = table.Column<bool>(type: "boolean", nullable: false, defaultValueSql: "false"),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("workflow_statuses_pkey", x => x.id);
                    table.UniqueConstraint("uq_workflow_statuses_code", x => new { x.workflow_id, x.code });
                    table.UniqueConstraint("uq_workflow_statuses_position", x => new { x.workflow_id, x.position });
                    table.CheckConstraint("ck_workflow_statuses_category", "category IN ('TODO', 'IN_PROGRESS', 'DONE')");
                    table.ForeignKey(
                        name: "fk_workflow_statuses_workflow",
                        column: x => x.workflow_id,
                        principalTable: "workflows",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "employee_onboarding_requests",
                columns: table => new
                {
                    issue_id = table.Column<long>(type: "bigint", nullable: false),
                    tenant_id = table.Column<long>(type: "bigint", nullable: false),
                    data = table.Column<string>(type: "jsonb", nullable: false),
                    status = table.Column<string>(type: "text", nullable: false, defaultValueSql: "'SUBMITTED'::text"),
                    reviewed_by = table.Column<long>(type: "bigint", nullable: true),
                    reviewed_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    review_note = table.Column<string>(type: "text", nullable: true),
                    employee_id = table.Column<long>(type: "bigint", nullable: true),
                    revision = table.Column<int>(type: "integer", nullable: false, defaultValueSql: "1")
                },
                constraints: table =>
                {
                    table.PrimaryKey("employee_onboarding_requests_pkey", x => x.issue_id);
                    table.CheckConstraint("employee_onboarding_requests_check", "((status = 'COMPLETED'::text) = (employee_id IS NOT NULL))");
                    table.CheckConstraint("employee_onboarding_requests_status_check", "(status = ANY (ARRAY['SUBMITTED'::text, 'APPROVED'::text, 'REJECTED'::text, 'COMPLETED'::text]))");
                    table.ForeignKey(
                        name: "employee_onboarding_requests_tenant_id_issue_id_fkey",
                        columns: x => new { x.tenant_id, x.issue_id },
                        principalTable: "issues",
                        principalColumns: new[] { "tenant_id", "id" },
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "issue_assignees",
                columns: table => new
                {
                    issue_id = table.Column<long>(type: "bigint", nullable: false),
                    user_id = table.Column<long>(type: "bigint", nullable: false),
                    tenant_id = table.Column<long>(type: "bigint", nullable: false),
                    project_id = table.Column<long>(type: "bigint", nullable: false),
                    assigned_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_issue_assignees", x => new { x.issue_id, x.user_id });
                    table.ForeignKey(
                        name: "fk_issue_assignees_issue",
                        column: x => x.issue_id,
                        principalTable: "issues",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "issue_attachments",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    tenant_id = table.Column<long>(type: "bigint", nullable: false),
                    issue_id = table.Column<long>(type: "bigint", nullable: false),
                    file_name = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    object_key = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    content_type = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    file_size_bytes = table.Column<long>(type: "bigint", nullable: true),
                    uploaded_by_user_id = table.Column<long>(type: "bigint", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("issue_attachments_pkey", x => x.id);
                    table.ForeignKey(
                        name: "fk_issue_attachments_issue",
                        column: x => x.issue_id,
                        principalTable: "issues",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "issue_comments",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    tenant_id = table.Column<long>(type: "bigint", nullable: false),
                    issue_id = table.Column<long>(type: "bigint", nullable: false),
                    author_user_id = table.Column<long>(type: "bigint", nullable: false),
                    body = table.Column<string>(type: "text", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("issue_comments_pkey", x => x.id);
                    table.ForeignKey(
                        name: "fk_issue_comments_issue",
                        column: x => x.issue_id,
                        principalTable: "issues",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "issue_history",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    tenant_id = table.Column<long>(type: "bigint", nullable: false),
                    issue_id = table.Column<long>(type: "bigint", nullable: false),
                    changed_by_user_id = table.Column<long>(type: "bigint", nullable: true),
                    field_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    old_value = table.Column<string>(type: "text", nullable: true),
                    new_value = table.Column<string>(type: "text", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("issue_history_pkey", x => x.id);
                    table.ForeignKey(
                        name: "fk_issue_history_issue",
                        column: x => x.issue_id,
                        principalTable: "issues",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "issue_labels",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    tenant_id = table.Column<long>(type: "bigint", nullable: false),
                    issue_id = table.Column<long>(type: "bigint", nullable: false),
                    label = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("issue_labels_pkey", x => x.id);
                    table.UniqueConstraint("uq_issue_labels", x => new { x.issue_id, x.label });
                    table.ForeignKey(
                        name: "fk_issue_labels_issue",
                        column: x => x.issue_id,
                        principalTable: "issues",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_issue_labels_tenant_issue",
                        columns: x => new { x.tenant_id, x.issue_id },
                        principalTable: "issues",
                        principalColumns: new[] { "tenant_id", "id" },
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "issue_links",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    tenant_id = table.Column<long>(type: "bigint", nullable: false),
                    source_issue_id = table.Column<long>(type: "bigint", nullable: false),
                    target_issue_id = table.Column<long>(type: "bigint", nullable: false),
                    link_type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    created_by_user_id = table.Column<long>(type: "bigint", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("issue_links_pkey", x => x.id);
                    table.CheckConstraint("ck_issue_links_not_self", "(source_issue_id <> target_issue_id)");
                    table.CheckConstraint("ck_issue_links_type", "link_type IN ('BLOCKS', 'IS_BLOCKED_BY', 'DUPLICATES', 'IS_DUPLICATED_BY', 'RELATES_TO')");
                    table.ForeignKey(
                        name: "fk_issue_links_source",
                        column: x => x.source_issue_id,
                        principalTable: "issues",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_issue_links_target",
                        column: x => x.target_issue_id,
                        principalTable: "issues",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "issue_releases",
                columns: table => new
                {
                    issue_id = table.Column<long>(type: "bigint", nullable: false),
                    release_id = table.Column<long>(type: "bigint", nullable: false),
                    kind = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    tenant_id = table.Column<long>(type: "bigint", nullable: false),
                    project_id = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("issue_releases_pkey", x => new { x.issue_id, x.release_id, x.kind });
                    table.CheckConstraint("issue_releases_kind_check", "kind IN ('FIX', 'AFFECTS')");
                    table.ForeignKey(
                        name: "issue_releases_tenant_id_project_id_issue_id_fkey",
                        columns: x => new { x.tenant_id, x.project_id, x.issue_id },
                        principalTable: "issues",
                        principalColumns: new[] { "tenant_id", "project_id", "id" },
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "issue_releases_tenant_id_project_id_release_id_fkey",
                        columns: x => new { x.tenant_id, x.project_id, x.release_id },
                        principalTable: "releases",
                        principalColumns: new[] { "tenant_id", "project_id", "id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "sprint_issues",
                columns: table => new
                {
                    sprint_id = table.Column<long>(type: "bigint", nullable: false),
                    issue_id = table.Column<long>(type: "bigint", nullable: false),
                    added_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_sprint_issues", x => new { x.sprint_id, x.issue_id });
                    table.ForeignKey(
                        name: "fk_sprint_issues_issue",
                        column: x => x.issue_id,
                        principalTable: "issues",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_sprint_issues_sprint",
                        column: x => x.sprint_id,
                        principalTable: "sprints",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "work_logs",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    tenant_id = table.Column<long>(type: "bigint", nullable: false),
                    user_id = table.Column<long>(type: "bigint", nullable: false),
                    issue_id = table.Column<long>(type: "bigint", nullable: false),
                    project_id = table.Column<long>(type: "bigint", nullable: false),
                    period_id = table.Column<long>(type: "bigint", nullable: false),
                    work_date = table.Column<DateOnly>(type: "date", nullable: false),
                    duration_minutes = table.Column<int>(type: "integer", nullable: false),
                    description = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: true),
                    billable = table.Column<bool>(type: "boolean", nullable: false, defaultValueSql: "false"),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    start_time = table.Column<TimeOnly>(type: "time without time zone", nullable: true),
                    end_time = table.Column<TimeOnly>(type: "time without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("work_logs_pkey", x => x.id);
                    table.CheckConstraint("ck_work_log_times", "(((start_time IS NULL) AND (end_time IS NULL)) OR ((start_time IS NOT NULL) AND (end_time IS NOT NULL) AND (end_time > start_time) AND (EXTRACT(second FROM start_time) = (0)::numeric) AND (EXTRACT(second FROM end_time) = (0)::numeric) AND ((duration_minutes)::numeric = (EXTRACT(epoch FROM (end_time - start_time)) / (60)::numeric))))");
                    table.CheckConstraint("work_logs_duration_minutes_check", "((duration_minutes >= 1) AND (duration_minutes <= 1440))");
                    table.ForeignKey(
                        name: "work_logs_tenant_id_project_id_fkey",
                        columns: x => new { x.tenant_id, x.project_id },
                        principalTable: "projects",
                        principalColumns: new[] { "tenant_id", "id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "work_logs_tenant_id_project_id_issue_id_fkey",
                        columns: x => new { x.tenant_id, x.project_id, x.issue_id },
                        principalTable: "issues",
                        principalColumns: new[] { "tenant_id", "project_id", "id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "work_logs_tenant_id_user_id_period_id_fkey",
                        columns: x => new { x.tenant_id, x.user_id, x.period_id },
                        principalTable: "timesheet_periods",
                        principalColumns: new[] { "tenant_id", "user_id", "id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "workflow_transitions",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    tenant_id = table.Column<long>(type: "bigint", nullable: false),
                    workflow_id = table.Column<long>(type: "bigint", nullable: false),
                    from_status_id = table.Column<long>(type: "bigint", nullable: true),
                    to_status_id = table.Column<long>(type: "bigint", nullable: false),
                    code = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    requires_permission = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("workflow_transitions_pkey", x => x.id);
                    table.UniqueConstraint("uq_workflow_transition_code", x => new { x.workflow_id, x.code });
                    table.CheckConstraint("ck_workflow_transition_not_same", "((from_status_id IS NULL) OR (from_status_id <> to_status_id))");
                    table.ForeignKey(
                        name: "fk_workflow_transitions_from_status",
                        column: x => x.from_status_id,
                        principalTable: "workflow_statuses",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_workflow_transitions_to_status",
                        column: x => x.to_status_id,
                        principalTable: "workflow_statuses",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_workflow_transitions_workflow",
                        column: x => x.workflow_id,
                        principalTable: "workflows",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "idx_board_columns_board_id",
                table: "board_columns",
                column: "board_id");

            migrationBuilder.CreateIndex(
                name: "idx_boards_project_id",
                table: "boards",
                column: "project_id");

            migrationBuilder.CreateIndex(
                name: "IX_components_tenant_id_project_id",
                table: "components",
                columns: new[] { "tenant_id", "project_id" });

            migrationBuilder.CreateIndex(
                name: "IX_employee_onboarding_requests_tenant_id_issue_id",
                table: "employee_onboarding_requests",
                columns: new[] { "tenant_id", "issue_id" });

            migrationBuilder.CreateIndex(
                name: "ix_employee_onboarding_tenant_status",
                table: "employee_onboarding_requests",
                columns: new[] { "tenant_id", "status" });

            migrationBuilder.CreateIndex(
                name: "ix_issue_activity_scope",
                table: "issue_activity",
                columns: new[] { "tenant_id", "entity_type", "entity_id", "occurred_at" });

            migrationBuilder.CreateIndex(
                name: "ix_issue_assignees_tenant_user",
                table: "issue_assignees",
                columns: new[] { "tenant_id", "user_id" });

            migrationBuilder.CreateIndex(
                name: "idx_issue_attachments_issue_id",
                table: "issue_attachments",
                column: "issue_id");

            migrationBuilder.CreateIndex(
                name: "idx_issue_attachments_object_key",
                table: "issue_attachments",
                column: "object_key");

            migrationBuilder.CreateIndex(
                name: "idx_issue_comments_author_user_id",
                table: "issue_comments",
                column: "author_user_id");

            migrationBuilder.CreateIndex(
                name: "idx_issue_comments_issue_id",
                table: "issue_comments",
                column: "issue_id");

            migrationBuilder.CreateIndex(
                name: "ix_issue_file_objects_scope",
                table: "issue_file_objects",
                columns: new[] { "tenant_id", "issue_id" });

            migrationBuilder.CreateIndex(
                name: "idx_issue_history_changed_by",
                table: "issue_history",
                column: "changed_by_user_id");

            migrationBuilder.CreateIndex(
                name: "idx_issue_history_created_at",
                table: "issue_history",
                columns: new[] { "issue_id", "created_at" });

            migrationBuilder.CreateIndex(
                name: "idx_issue_history_issue_id",
                table: "issue_history",
                column: "issue_id");

            migrationBuilder.CreateIndex(
                name: "idx_issue_labels_issue_id",
                table: "issue_labels",
                column: "issue_id");

            migrationBuilder.CreateIndex(
                name: "idx_issue_labels_label",
                table: "issue_labels",
                column: "label");

            migrationBuilder.CreateIndex(
                name: "IX_issue_labels_tenant_id_issue_id",
                table: "issue_labels",
                columns: new[] { "tenant_id", "issue_id" });

            migrationBuilder.CreateIndex(
                name: "ix_labels_tenant_label",
                table: "issue_labels",
                columns: new[] { "tenant_id", "label", "issue_id" });

            migrationBuilder.CreateIndex(
                name: "idx_issue_links_source",
                table: "issue_links",
                column: "source_issue_id");

            migrationBuilder.CreateIndex(
                name: "idx_issue_links_target",
                table: "issue_links",
                column: "target_issue_id");

            migrationBuilder.CreateIndex(
                name: "ix_issue_releases_filter",
                table: "issue_releases",
                columns: new[] { "tenant_id", "release_id", "kind", "issue_id" });

            migrationBuilder.CreateIndex(
                name: "IX_issue_releases_tenant_id_project_id_issue_id",
                table: "issue_releases",
                columns: new[] { "tenant_id", "project_id", "issue_id" });

            migrationBuilder.CreateIndex(
                name: "IX_issue_releases_tenant_id_project_id_release_id",
                table: "issue_releases",
                columns: new[] { "tenant_id", "project_id", "release_id" });

            migrationBuilder.CreateIndex(
                name: "idx_issues_assignee_user_id",
                table: "issues",
                column: "assignee_user_id");

            migrationBuilder.CreateIndex(
                name: "idx_issues_component_id",
                table: "issues",
                column: "component_id");

            migrationBuilder.CreateIndex(
                name: "idx_issues_parent_issue_id",
                table: "issues",
                column: "parent_issue_id");

            migrationBuilder.CreateIndex(
                name: "idx_issues_priority",
                table: "issues",
                columns: new[] { "project_id", "priority" });

            migrationBuilder.CreateIndex(
                name: "idx_issues_project_id",
                table: "issues",
                column: "project_id");

            migrationBuilder.CreateIndex(
                name: "idx_issues_reporter_user_id",
                table: "issues",
                column: "reporter_user_id");

            migrationBuilder.CreateIndex(
                name: "idx_issues_status",
                table: "issues",
                columns: new[] { "project_id", "status_code" });

            migrationBuilder.CreateIndex(
                name: "idx_issues_tenant_id",
                table: "issues",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_backlog_order",
                table: "issues",
                columns: new[] { "tenant_id", "project_id", "backlog_order", "id" });

            migrationBuilder.CreateIndex(
                name: "ix_issues_tenant_deleted",
                table: "issues",
                columns: new[] { "tenant_id", "is_deleted" });

            migrationBuilder.CreateIndex(
                name: "uq_issues_label_scope",
                table: "issues",
                columns: new[] { "tenant_id", "id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_notifications_inbox",
                table: "notifications",
                columns: new[] { "tenant_id", "recipient_user_id", "created_at" });

            migrationBuilder.CreateIndex(
                name: "IX_notifications_timesheet_period_id",
                table: "notifications",
                column: "timesheet_period_id");

            migrationBuilder.CreateIndex(
                name: "ux_notifications_event_recipient",
                table: "notifications",
                columns: new[] { "tenant_id", "event_id", "recipient_user_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "idx_outbox_messages_cleanup",
                table: "outbox_messages",
                columns: new[] { "processed_at", "id" },
                filter: "(processed_at IS NOT NULL)");

            migrationBuilder.CreateIndex(
                name: "idx_outbox_messages_pending_claim",
                table: "outbox_messages",
                columns: new[] { "processed_at", "next_attempt_at", "locked_until", "id" });

            migrationBuilder.CreateIndex(
                name: "uq_outbox_messages_event_id",
                table: "outbox_messages",
                column: "event_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_allocations_user",
                table: "project_allocations",
                columns: new[] { "tenant_id", "user_id", "start_date" });

            migrationBuilder.CreateIndex(
                name: "IX_project_allocations_project_id",
                table: "project_allocations",
                column: "project_id");

            migrationBuilder.CreateIndex(
                name: "idx_project_repositories_github_repository_id",
                table: "project_repositories",
                column: "github_repository_id");

            migrationBuilder.CreateIndex(
                name: "idx_project_repositories_project_id",
                table: "project_repositories",
                column: "project_id");

            migrationBuilder.CreateIndex(
                name: "ix_projects_tenant_account",
                table: "projects",
                columns: new[] { "tenant_id", "account_id" });

            migrationBuilder.CreateIndex(
                name: "ix_projects_tenant_parent",
                table: "projects",
                columns: new[] { "tenant_id", "parent_project_id" });

            migrationBuilder.CreateIndex(
                name: "idx_releases_project_id",
                table: "releases",
                column: "project_id");

            migrationBuilder.CreateIndex(
                name: "idx_releases_status",
                table: "releases",
                columns: new[] { "project_id", "status" });

            migrationBuilder.CreateIndex(
                name: "uq_releases_scope",
                table: "releases",
                columns: new[] { "tenant_id", "project_id", "id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "idx_sprint_issues_issue_id",
                table: "sprint_issues",
                column: "issue_id");

            migrationBuilder.CreateIndex(
                name: "idx_sprints_project_id",
                table: "sprints",
                column: "project_id");

            migrationBuilder.CreateIndex(
                name: "idx_sprints_status",
                table: "sprints",
                columns: new[] { "project_id", "status" });

            migrationBuilder.CreateIndex(
                name: "ix_sprint_board",
                table: "sprints",
                columns: new[] { "tenant_id", "board_id", "status" });

            migrationBuilder.CreateIndex(
                name: "IX_sprints_board_id",
                table: "sprints",
                column: "board_id");

            migrationBuilder.CreateIndex(
                name: "IX_sprints_tenant_id_project_id",
                table: "sprints",
                columns: new[] { "tenant_id", "project_id" });

            migrationBuilder.CreateIndex(
                name: "ix_timesheet_periods_review",
                table: "timesheet_periods",
                columns: new[] { "tenant_id", "status", "period_start" });

            migrationBuilder.CreateIndex(
                name: "ix_work_logs_issue",
                table: "work_logs",
                columns: new[] { "tenant_id", "issue_id" });

            migrationBuilder.CreateIndex(
                name: "ix_work_logs_period",
                table: "work_logs",
                column: "period_id");

            migrationBuilder.CreateIndex(
                name: "ix_work_logs_project_date",
                table: "work_logs",
                columns: new[] { "tenant_id", "project_id", "work_date" });

            migrationBuilder.CreateIndex(
                name: "IX_work_logs_tenant_id_project_id_issue_id",
                table: "work_logs",
                columns: new[] { "tenant_id", "project_id", "issue_id" });

            migrationBuilder.CreateIndex(
                name: "IX_work_logs_tenant_id_user_id_period_id",
                table: "work_logs",
                columns: new[] { "tenant_id", "user_id", "period_id" });

            migrationBuilder.CreateIndex(
                name: "ix_work_logs_user_date",
                table: "work_logs",
                columns: new[] { "tenant_id", "user_id", "work_date" });

            migrationBuilder.CreateIndex(
                name: "idx_workflow_statuses_workflow_id",
                table: "workflow_statuses",
                column: "workflow_id");

            migrationBuilder.CreateIndex(
                name: "idx_workflow_transitions_from_status",
                table: "workflow_transitions",
                column: "from_status_id");

            migrationBuilder.CreateIndex(
                name: "idx_workflow_transitions_to_status",
                table: "workflow_transitions",
                column: "to_status_id");

            migrationBuilder.CreateIndex(
                name: "idx_workflow_transitions_workflow_id",
                table: "workflow_transitions",
                column: "workflow_id");

            migrationBuilder.CreateIndex(
                name: "idx_workflows_project_id",
                table: "workflows",
                column: "project_id");

            // PostgreSQL expression indexes and trigger functions have no EF model equivalent.
            migrationBuilder.Sql("CREATE OR REPLACE FUNCTION public.check_project_account_tree()\n RETURNS trigger\n LANGUAGE plpgsql\nAS $function$\nBEGIN\n IF NEW.parent_project_id IS NOT NULL AND NOT EXISTS (\n  SELECT 1 FROM projects p WHERE p.id=NEW.parent_project_id AND p.tenant_id=NEW.tenant_id AND p.account_id=NEW.account_id\n ) THEN RAISE EXCEPTION 'Subprojects must share their parent account'; END IF;\n IF EXISTS(SELECT 1 FROM projects c WHERE c.parent_project_id=NEW.id AND c.account_id<>NEW.account_id)\n THEN RAISE EXCEPTION 'Child projects must share the account'; END IF;\n RETURN NEW;\nEND $function$\n");
            migrationBuilder.Sql("CREATE TRIGGER projects_account_tree BEFORE INSERT OR UPDATE OF account_id, parent_project_id ON public.projects FOR EACH ROW EXECUTE FUNCTION check_project_account_tree()");
            migrationBuilder.Sql("CREATE UNIQUE INDEX uq_accounts_tenant_name ON public.accounts USING btree (tenant_id, upper(btrim((name)::text)))");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder) =>
            throw new NotSupportedException("Initial schema adoption is forward-only; restore a backup to roll back.");
    }
}
