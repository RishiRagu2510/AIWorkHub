using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace AIWorkHub.Database.Migrations.Identity.Migrations
{
    /// <inheritdoc />
    public partial class InitialIdentitySchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "career_profiles",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    code = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false, defaultValueSql: "true"),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_career_profiles", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "employee_outbox",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    event_id = table.Column<Guid>(type: "uuid", nullable: false),
                    payload = table.Column<string>(type: "jsonb", nullable: false),
                    occurred_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    processed_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    attempt_count = table.Column<int>(type: "integer", nullable: false, defaultValueSql: "0"),
                    next_attempt_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    locked_until = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    locked_by = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("employee_outbox_pkey", x => x.id);
                    table.UniqueConstraint("employee_outbox_event_id_key", x => x.event_id);
                });

            migrationBuilder.CreateTable(
                name: "grades",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    code = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    display_order = table.Column<int>(type: "integer", nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false, defaultValueSql: "true"),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    family = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_grades", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "permissions",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    code = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    description = table.Column<string>(type: "text", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("permissions_pkey", x => x.id);
                    table.UniqueConstraint("uq_permissions_code", x => x.code);
                });

            migrationBuilder.CreateTable(
                name: "schema_data_cleanups",
                columns: table => new
                {
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    applied_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("schema_data_cleanups_pkey", x => x.name);
                });

            migrationBuilder.CreateTable(
                name: "skills",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    code = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    category = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    description = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false, defaultValueSql: "true"),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_skills", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "tenants",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    email_domain = table.Column<string>(type: "character varying(253)", maxLength: 253, nullable: true),
                    name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    slug = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false, defaultValueSql: "'ACTIVE'::character varying"),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("tenants_pkey", x => x.id);
                    table.UniqueConstraint("uq_tenants_slug", x => x.slug);
                    table.CheckConstraint("ck_tenants_status", "status IN ('ACTIVE', 'SUSPENDED', 'DISABLED')");
                });

            migrationBuilder.CreateTable(
                name: "career_levels",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    career_profile_id = table.Column<long>(type: "bigint", nullable: false),
                    grade_id = table.Column<long>(type: "bigint", nullable: false),
                    career_title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    display_order = table.Column<int>(type: "integer", nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false, defaultValueSql: "true"),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_career_levels", x => x.id);
                    table.UniqueConstraint("uq_career_levels_profile_id", x => new { x.career_profile_id, x.id });
                    table.ForeignKey(
                        name: "FK_career_levels_career_profiles_career_profile_id",
                        column: x => x.career_profile_id,
                        principalTable: "career_profiles",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_career_levels_grades_grade_id",
                        column: x => x.grade_id,
                        principalTable: "grades",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "email_verifications",
                columns: table => new
                {
                    token_hash = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    tenant_id = table.Column<long>(type: "bigint", nullable: false),
                    email = table.Column<string>(type: "character varying(320)", maxLength: 320, nullable: false),
                    display_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    expires_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    consumed_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("email_verifications_pkey", x => x.token_hash);
                    table.ForeignKey(
                        name: "email_verifications_tenant_id_fkey",
                        column: x => x.tenant_id,
                        principalTable: "tenants",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "employee_absence_policy",
                columns: table => new
                {
                    tenant_id = table.Column<long>(type: "bigint", nullable: false),
                    year = table.Column<int>(type: "integer", nullable: false),
                    casual_days = table.Column<int>(type: "integer", nullable: false),
                    sick_days = table.Column<int>(type: "integer", nullable: false),
                    earned_days = table.Column<int>(type: "integer", nullable: false),
                    holidays = table.Column<string>(type: "jsonb", nullable: false, defaultValueSql: "'[]'::jsonb"),
                    version = table.Column<int>(type: "integer", nullable: false, defaultValueSql: "1")
                },
                constraints: table =>
                {
                    table.PrimaryKey("employee_absence_policy_pkey", x => new { x.tenant_id, x.year });
                    table.CheckConstraint("employee_absence_policy_casual_days_check", "((casual_days >= 0) AND (casual_days <= 366))");
                    table.CheckConstraint("employee_absence_policy_earned_days_check", "((earned_days >= 0) AND (earned_days <= 366))");
                    table.CheckConstraint("employee_absence_policy_sick_days_check", "((sick_days >= 0) AND (sick_days <= 366))");
                    table.CheckConstraint("employee_absence_policy_year_check", "((year >= 2000) AND (year <= 2200))");
                    table.ForeignKey(
                        name: "employee_absence_policy_tenant_id_fkey",
                        column: x => x.tenant_id,
                        principalTable: "tenants",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "employee_references",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    tenant_id = table.Column<long>(type: "bigint", nullable: false),
                    kind = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    name = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("employee_references_pkey", x => x.id);
                    table.UniqueConstraint("employee_references_tenant_id_id_key", x => new { x.tenant_id, x.id });
                    table.UniqueConstraint("employee_references_tenant_id_kind_name_key", x => new { x.tenant_id, x.kind, x.name });
                    table.CheckConstraint("employee_references_kind_check", "kind IN ('DEPARTMENT', 'DISCIPLINE', 'JOB_TITLE', 'DESIGNATION', 'GRADE', 'LOCATION')");
                    table.ForeignKey(
                        name: "employee_references_tenant_id_fkey",
                        column: x => x.tenant_id,
                        principalTable: "tenants",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "identity_providers",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    tenant_id = table.Column<long>(type: "bigint", nullable: false),
                    provider_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    provider_type = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    client_id = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    authority = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    enabled = table.Column<bool>(type: "boolean", nullable: false, defaultValueSql: "true"),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("identity_providers_pkey", x => x.id);
                    table.CheckConstraint("ck_identity_providers_type", "provider_type IN ('GOOGLE', 'MICROSOFT', 'OIDC')");
                    table.ForeignKey(
                        name: "fk_identity_providers_tenant",
                        column: x => x.tenant_id,
                        principalTable: "tenants",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "roles",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    tenant_id = table.Column<long>(type: "bigint", nullable: false),
                    code = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    description = table.Column<string>(type: "text", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("roles_pkey", x => x.id);
                    table.UniqueConstraint("uq_roles_tenant_code", x => new { x.tenant_id, x.code });
                    table.ForeignKey(
                        name: "fk_roles_tenant",
                        column: x => x.tenant_id,
                        principalTable: "tenants",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "teams",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    tenant_id = table.Column<long>(type: "bigint", nullable: false),
                    name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    code = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    description = table.Column<string>(type: "text", nullable: true),
                    status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false, defaultValueSql: "'ACTIVE'::character varying"),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("teams_pkey", x => x.id);
                    table.UniqueConstraint("uq_teams_tenant_code", x => new { x.tenant_id, x.code });
                    table.CheckConstraint("ck_teams_status", "status IN ('ACTIVE', 'DISABLED')");
                    table.ForeignKey(
                        name: "fk_teams_tenant",
                        column: x => x.tenant_id,
                        principalTable: "tenants",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tenant_invitations",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<long>(type: "bigint", nullable: false),
                    email = table.Column<string>(type: "character varying(320)", maxLength: 320, nullable: false),
                    role_code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false, defaultValueSql: "'DEVELOPER'::character varying"),
                    invited_by_user_id = table.Column<long>(type: "bigint", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    expires_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    accepted_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    revoked_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("tenant_invitations_pkey", x => x.id);
                    table.CheckConstraint("tenant_invitations_role_code_check", "((role_code)::text = 'DEVELOPER'::text)");
                    table.ForeignKey(
                        name: "tenant_invitations_tenant_id_fkey",
                        column: x => x.tenant_id,
                        principalTable: "tenants",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "tenant_settings",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    tenant_id = table.Column<long>(type: "bigint", nullable: false),
                    timezone = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false, defaultValueSql: "'UTC'::character varying"),
                    locale = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, defaultValueSql: "'en-US'::character varying"),
                    settings = table.Column<string>(type: "jsonb", nullable: false, defaultValueSql: "'{}'::jsonb"),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("tenant_settings_pkey", x => x.id);
                    table.UniqueConstraint("uq_tenant_settings_tenant", x => x.tenant_id);
                    table.ForeignKey(
                        name: "fk_tenant_settings_tenant",
                        column: x => x.tenant_id,
                        principalTable: "tenants",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "users",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    tenant_id = table.Column<long>(type: "bigint", nullable: false),
                    email = table.Column<string>(type: "character varying(320)", maxLength: 320, nullable: false),
                    display_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false, defaultValueSql: "'ACTIVE'::character varying"),
                    email_verified = table.Column<bool>(type: "boolean", nullable: false, defaultValueSql: "false"),
                    last_login_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("users_pkey", x => x.id);
                    table.UniqueConstraint("AK_users_tenant_id_id", x => new { x.tenant_id, x.id });
                    table.UniqueConstraint("uq_users_tenant_email", x => new { x.tenant_id, x.email });
                    table.CheckConstraint("ck_users_status", "status IN ('ACTIVE', 'SUSPENDED', 'DISABLED')");
                    table.ForeignKey(
                        name: "fk_users_tenant",
                        column: x => x.tenant_id,
                        principalTable: "tenants",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "career_level_skills",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    career_level_id = table.Column<long>(type: "bigint", nullable: false),
                    skill_id = table.Column<long>(type: "bigint", nullable: false),
                    required_proficiency = table.Column<int>(type: "integer", nullable: false),
                    target_proficiency = table.Column<int>(type: "integer", nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false, defaultValueSql: "true"),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_career_level_skills", x => x.id);
                    table.ForeignKey(
                        name: "FK_career_level_skills_career_levels_career_level_id",
                        column: x => x.career_level_id,
                        principalTable: "career_levels",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_career_level_skills_skills_skill_id",
                        column: x => x.skill_id,
                        principalTable: "skills",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "role_permissions",
                columns: table => new
                {
                    role_id = table.Column<long>(type: "bigint", nullable: false),
                    permission_id = table.Column<long>(type: "bigint", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_role_permissions", x => new { x.role_id, x.permission_id });
                    table.ForeignKey(
                        name: "fk_role_permissions_permission",
                        column: x => x.permission_id,
                        principalTable: "permissions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_role_permissions_role",
                        column: x => x.role_id,
                        principalTable: "roles",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "employees",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    tenant_id = table.Column<long>(type: "bigint", nullable: false),
                    user_id = table.Column<long>(type: "bigint", nullable: false),
                    employee_code = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    first_name = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    last_name = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    preferred_name = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: true),
                    work_email = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    phone = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: true),
                    profile_photo_url = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: true),
                    department_id = table.Column<long>(type: "bigint", nullable: true),
                    discipline_id = table.Column<long>(type: "bigint", nullable: true),
                    job_title_id = table.Column<long>(type: "bigint", nullable: true),
                    designation_id = table.Column<long>(type: "bigint", nullable: true),
                    grade_id = table.Column<long>(type: "bigint", nullable: true),
                    location_id = table.Column<long>(type: "bigint", nullable: true),
                    manager_employee_id = table.Column<long>(type: "bigint", nullable: true),
                    employment_type = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    employment_status = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    joining_date = table.Column<DateOnly>(type: "date", nullable: false),
                    end_date = table.Column<DateOnly>(type: "date", nullable: true),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValueSql: "false"),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    career_profile_id = table.Column<long>(type: "bigint", nullable: true),
                    career_level_id = table.Column<long>(type: "bigint", nullable: true),
                    work_address = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    aadhar_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    permanent_address = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    emergency_contact_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    emergency_contact_phone = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    emergency_contact_relation = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("employees_pkey", x => x.id);
                    table.UniqueConstraint("employees_tenant_id_employee_code_key", x => new { x.tenant_id, x.employee_code });
                    table.UniqueConstraint("employees_tenant_id_id_key", x => new { x.tenant_id, x.id });
                    table.UniqueConstraint("employees_tenant_id_user_id_key", x => new { x.tenant_id, x.user_id });
                    table.CheckConstraint("ck_employees_career_profile", "((career_level_id IS NULL) OR (career_profile_id IS NOT NULL))");
                    table.CheckConstraint("employees_check", "((end_date IS NULL) OR (end_date >= joining_date))");
                    table.CheckConstraint("employees_employment_status_check", "employment_status IN ('ACTIVE', 'ON_LEAVE', 'TERMINATED', 'INACTIVE')");
                    table.CheckConstraint("employees_employment_type_check", "employment_type IN ('FULL_TIME', 'PART_TIME', 'CONTRACT', 'INTERN')");
                    table.ForeignKey(
                        name: "FK_employees_career_levels_career_profile_id_career_level_id",
                        columns: x => new { x.career_profile_id, x.career_level_id },
                        principalTable: "career_levels",
                        principalColumns: new[] { "career_profile_id", "id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_employees_career_profiles_career_profile_id",
                        column: x => x.career_profile_id,
                        principalTable: "career_profiles",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "employees_tenant_id_fkey",
                        column: x => x.tenant_id,
                        principalTable: "tenants",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "employees_tenant_id_user_id_fkey",
                        columns: x => new { x.tenant_id, x.user_id },
                        principalTable: "users",
                        principalColumns: new[] { "tenant_id", "id" });
                    table.ForeignKey(
                        name: "fk_employees_department_id",
                        columns: x => new { x.tenant_id, x.department_id },
                        principalTable: "employee_references",
                        principalColumns: new[] { "tenant_id", "id" });
                    table.ForeignKey(
                        name: "fk_employees_designation_id",
                        columns: x => new { x.tenant_id, x.designation_id },
                        principalTable: "employee_references",
                        principalColumns: new[] { "tenant_id", "id" });
                    table.ForeignKey(
                        name: "fk_employees_discipline_id",
                        columns: x => new { x.tenant_id, x.discipline_id },
                        principalTable: "employee_references",
                        principalColumns: new[] { "tenant_id", "id" });
                    table.ForeignKey(
                        name: "fk_employees_grade_id",
                        columns: x => new { x.tenant_id, x.grade_id },
                        principalTable: "employee_references",
                        principalColumns: new[] { "tenant_id", "id" });
                    table.ForeignKey(
                        name: "fk_employees_job_title_id",
                        columns: x => new { x.tenant_id, x.job_title_id },
                        principalTable: "employee_references",
                        principalColumns: new[] { "tenant_id", "id" });
                    table.ForeignKey(
                        name: "fk_employees_location_id",
                        columns: x => new { x.tenant_id, x.location_id },
                        principalTable: "employee_references",
                        principalColumns: new[] { "tenant_id", "id" });
                    table.ForeignKey(
                        name: "fk_employees_manager_employee_id",
                        columns: x => new { x.tenant_id, x.manager_employee_id },
                        principalTable: "employees",
                        principalColumns: new[] { "tenant_id", "id" });
                });

            migrationBuilder.CreateTable(
                name: "local_credentials",
                columns: table => new
                {
                    user_id = table.Column<long>(type: "bigint", nullable: false),
                    password_hash = table.Column<string>(type: "character varying(512)", maxLength: 512, nullable: false),
                    failed_attempts = table.Column<int>(type: "integer", nullable: false, defaultValueSql: "0"),
                    locked_until = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("local_credentials_pkey", x => x.user_id);
                    table.ForeignKey(
                        name: "local_credentials_user_id_fkey",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "team_members",
                columns: table => new
                {
                    team_id = table.Column<long>(type: "bigint", nullable: false),
                    user_id = table.Column<long>(type: "bigint", nullable: false),
                    joined_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_team_members", x => new { x.team_id, x.user_id });
                    table.ForeignKey(
                        name: "fk_team_members_team",
                        column: x => x.team_id,
                        principalTable: "teams",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_team_members_user",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "user_external_identities",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    user_id = table.Column<long>(type: "bigint", nullable: false),
                    identity_provider_id = table.Column<long>(type: "bigint", nullable: false),
                    external_subject = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    email = table.Column<string>(type: "character varying(320)", maxLength: 320, nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("user_external_identities_pkey", x => x.id);
                    table.UniqueConstraint("uq_external_identity", x => new { x.identity_provider_id, x.external_subject });
                    table.ForeignKey(
                        name: "fk_external_identity_provider",
                        column: x => x.identity_provider_id,
                        principalTable: "identity_providers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_external_identity_user",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "user_roles",
                columns: table => new
                {
                    user_id = table.Column<long>(type: "bigint", nullable: false),
                    role_id = table.Column<long>(type: "bigint", nullable: false),
                    tenant_id = table.Column<long>(type: "bigint", nullable: false),
                    assigned_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_user_roles", x => new { x.user_id, x.role_id });
                    table.ForeignKey(
                        name: "fk_user_roles_role",
                        column: x => x.role_id,
                        principalTable: "roles",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_user_roles_tenant",
                        column: x => x.tenant_id,
                        principalTable: "tenants",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_user_roles_user",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "user_sessions",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    user_id = table.Column<long>(type: "bigint", nullable: false),
                    session_token_hash = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    expires_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    revoked_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    last_seen_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    login_method = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, defaultValueSql: "'GOOGLE'::character varying")
                },
                constraints: table =>
                {
                    table.PrimaryKey("user_sessions_pkey", x => x.id);
                    table.UniqueConstraint("uq_user_sessions_token_hash", x => x.session_token_hash);
                    table.ForeignKey(
                        name: "fk_user_sessions_user",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "employee_absence_requests",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    tenant_id = table.Column<long>(type: "bigint", nullable: false),
                    employee_id = table.Column<long>(type: "bigint", nullable: false),
                    kind = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    start_date = table.Column<DateOnly>(type: "date", nullable: false),
                    end_date = table.Column<DateOnly>(type: "date", nullable: false),
                    days = table.Column<int>(type: "integer", nullable: false),
                    reason = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, defaultValueSql: "'PENDING'::character varying"),
                    decision_note = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    decided_by = table.Column<long>(type: "bigint", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    version = table.Column<int>(type: "integer", nullable: false, defaultValueSql: "1")
                },
                constraints: table =>
                {
                    table.PrimaryKey("employee_absence_requests_pkey", x => x.id);
                    table.CheckConstraint("employee_absence_requests_check", "(end_date >= start_date)");
                    table.CheckConstraint("employee_absence_requests_check1", "(EXTRACT(year FROM start_date) = EXTRACT(year FROM end_date))");
                    table.CheckConstraint("employee_absence_requests_days_check", "(days > 0)");
                    table.CheckConstraint("employee_absence_requests_kind_check", "kind IN ('CASUAL', 'SICK', 'EARNED', 'UNPAID', 'WFH')");
                    table.CheckConstraint("employee_absence_requests_status_check", "status IN ('PENDING', 'APPROVED', 'REJECTED', 'CANCELLED')");
                    table.ForeignKey(
                        name: "employee_absence_requests_decided_by_fkey",
                        column: x => x.decided_by,
                        principalTable: "users",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "employee_absence_requests_employee_id_fkey",
                        column: x => x.employee_id,
                        principalTable: "employees",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "employee_absence_requests_tenant_id_fkey",
                        column: x => x.tenant_id,
                        principalTable: "tenants",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "employee_career_history",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    tenant_id = table.Column<long>(type: "bigint", nullable: false),
                    employee_id = table.Column<long>(type: "bigint", nullable: false),
                    effective_date = table.Column<DateOnly>(type: "date", nullable: true),
                    recorded_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    recorded_by = table.Column<long>(type: "bigint", nullable: false),
                    change_type = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    snapshot = table.Column<string>(type: "jsonb", nullable: false),
                    note = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("employee_career_history_pkey", x => x.id);
                    table.ForeignKey(
                        name: "employee_career_history_employee_id_fkey",
                        column: x => x.employee_id,
                        principalTable: "employees",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "employee_career_history_recorded_by_fkey",
                        column: x => x.recorded_by,
                        principalTable: "users",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "employee_career_history_tenant_id_fkey",
                        column: x => x.tenant_id,
                        principalTable: "tenants",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "employee_certifications",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    tenant_id = table.Column<long>(type: "bigint", nullable: false),
                    employee_id = table.Column<long>(type: "bigint", nullable: false),
                    name = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    issuer = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    issued_date = table.Column<DateOnly>(type: "date", nullable: false),
                    expiry_date = table.Column<DateOnly>(type: "date", nullable: true),
                    credential_url = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: true),
                    credential_id = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("employee_certifications_pkey", x => x.id);
                    table.UniqueConstraint("employee_certifications_tenant_id_id_key", x => new { x.tenant_id, x.id });
                    table.ForeignKey(
                        name: "employee_certifications_tenant_id_employee_id_fkey",
                        columns: x => new { x.tenant_id, x.employee_id },
                        principalTable: "employees",
                        principalColumns: new[] { "tenant_id", "id" });
                    table.ForeignKey(
                        name: "employee_certifications_tenant_id_fkey",
                        column: x => x.tenant_id,
                        principalTable: "tenants",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "employee_compensations",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    tenant_id = table.Column<long>(type: "bigint", nullable: false),
                    employee_id = table.Column<long>(type: "bigint", nullable: false),
                    ctc = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    bonus = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    currency = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    effective_from = table.Column<DateOnly>(type: "date", nullable: false),
                    effective_to = table.Column<DateOnly>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("employee_compensations_pkey", x => x.id);
                    table.UniqueConstraint("employee_compensations_tenant_id_id_key", x => new { x.tenant_id, x.id });
                    table.CheckConstraint("employee_compensations_check", "((ctc >= (0)::numeric) AND (bonus >= (0)::numeric))");
                    table.CheckConstraint("employee_compensations_check1", "((effective_to IS NULL) OR (effective_to >= effective_from))");
                    table.ForeignKey(
                        name: "employee_compensations_tenant_id_employee_id_fkey",
                        columns: x => new { x.tenant_id, x.employee_id },
                        principalTable: "employees",
                        principalColumns: new[] { "tenant_id", "id" });
                    table.ForeignKey(
                        name: "employee_compensations_tenant_id_fkey",
                        column: x => x.tenant_id,
                        principalTable: "tenants",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "employee_educations",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    tenant_id = table.Column<long>(type: "bigint", nullable: false),
                    employee_id = table.Column<long>(type: "bigint", nullable: false),
                    institution = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    qualification = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    start_date = table.Column<DateOnly>(type: "date", nullable: false),
                    end_date = table.Column<DateOnly>(type: "date", nullable: true),
                    field_of_study = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("employee_educations_pkey", x => x.id);
                    table.UniqueConstraint("employee_educations_tenant_id_id_key", x => new { x.tenant_id, x.id });
                    table.ForeignKey(
                        name: "employee_educations_tenant_id_employee_id_fkey",
                        columns: x => new { x.tenant_id, x.employee_id },
                        principalTable: "employees",
                        principalColumns: new[] { "tenant_id", "id" });
                    table.ForeignKey(
                        name: "employee_educations_tenant_id_fkey",
                        column: x => x.tenant_id,
                        principalTable: "tenants",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "employee_experiences",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    tenant_id = table.Column<long>(type: "bigint", nullable: false),
                    employee_id = table.Column<long>(type: "bigint", nullable: false),
                    company = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    title = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    description = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: true),
                    start_date = table.Column<DateOnly>(type: "date", nullable: false),
                    end_date = table.Column<DateOnly>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("employee_experiences_pkey", x => x.id);
                    table.UniqueConstraint("employee_experiences_tenant_id_id_key", x => new { x.tenant_id, x.id });
                    table.ForeignKey(
                        name: "employee_experiences_tenant_id_employee_id_fkey",
                        columns: x => new { x.tenant_id, x.employee_id },
                        principalTable: "employees",
                        principalColumns: new[] { "tenant_id", "id" });
                    table.ForeignKey(
                        name: "employee_experiences_tenant_id_fkey",
                        column: x => x.tenant_id,
                        principalTable: "tenants",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "employee_languages",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    tenant_id = table.Column<long>(type: "bigint", nullable: false),
                    employee_id = table.Column<long>(type: "bigint", nullable: false),
                    name = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    proficiency = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("employee_languages_pkey", x => x.id);
                    table.UniqueConstraint("employee_languages_tenant_id_id_key", x => new { x.tenant_id, x.id });
                    table.ForeignKey(
                        name: "employee_languages_tenant_id_employee_id_fkey",
                        columns: x => new { x.tenant_id, x.employee_id },
                        principalTable: "employees",
                        principalColumns: new[] { "tenant_id", "id" });
                    table.ForeignKey(
                        name: "employee_languages_tenant_id_fkey",
                        column: x => x.tenant_id,
                        principalTable: "tenants",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "employee_onboarding_links",
                columns: table => new
                {
                    tenant_id = table.Column<long>(type: "bigint", nullable: false),
                    issue_id = table.Column<long>(type: "bigint", nullable: false),
                    employee_id = table.Column<long>(type: "bigint", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("employee_onboarding_links_pkey", x => new { x.tenant_id, x.issue_id });
                    table.UniqueConstraint("employee_onboarding_links_tenant_id_employee_id_key", x => new { x.tenant_id, x.employee_id });
                    table.ForeignKey(
                        name: "employee_onboarding_links_tenant_id_employee_id_fkey",
                        columns: x => new { x.tenant_id, x.employee_id },
                        principalTable: "employees",
                        principalColumns: new[] { "tenant_id", "id" });
                    table.ForeignKey(
                        name: "employee_onboarding_links_tenant_id_fkey",
                        column: x => x.tenant_id,
                        principalTable: "tenants",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "employee_skills",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    tenant_id = table.Column<long>(type: "bigint", nullable: false),
                    employee_id = table.Column<long>(type: "bigint", nullable: false),
                    skill_name = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    category = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: true),
                    proficiency = table.Column<int>(type: "integer", nullable: false),
                    years_of_experience = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    last_used_date = table.Column<DateOnly>(type: "date", nullable: true),
                    skill_id = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("employee_skills_pkey", x => x.id);
                    table.UniqueConstraint("employee_skills_tenant_id_employee_id_skill_name_key", x => new { x.tenant_id, x.employee_id, x.skill_name });
                    table.UniqueConstraint("employee_skills_tenant_id_id_key", x => new { x.tenant_id, x.id });
                    table.CheckConstraint("employee_skills_proficiency_check", "((proficiency >= 1) AND (proficiency <= 5))");
                    table.CheckConstraint("employee_skills_years_of_experience_check", "((years_of_experience >= (0)::numeric) AND (years_of_experience <= (80)::numeric))");
                    table.ForeignKey(
                        name: "employee_skills_skill_id_fkey",
                        column: x => x.skill_id,
                        principalTable: "skills",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "employee_skills_tenant_id_employee_id_fkey",
                        columns: x => new { x.tenant_id, x.employee_id },
                        principalTable: "employees",
                        principalColumns: new[] { "tenant_id", "id" });
                    table.ForeignKey(
                        name: "employee_skills_tenant_id_fkey",
                        column: x => x.tenant_id,
                        principalTable: "tenants",
                        principalColumn: "id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_career_level_skills_skill_id",
                table: "career_level_skills",
                column: "skill_id");

            migrationBuilder.CreateIndex(
                name: "uq_career_level_skills_level_skill",
                table: "career_level_skills",
                columns: new[] { "career_level_id", "skill_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_career_levels_grade_id",
                table: "career_levels",
                column: "grade_id");

            migrationBuilder.CreateIndex(
                name: "uq_career_levels_profile_grade",
                table: "career_levels",
                columns: new[] { "career_profile_id", "grade_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_career_profiles_code",
                table: "career_profiles",
                column: "code");

            migrationBuilder.CreateIndex(
                name: "uq_career_profiles_code_name",
                table: "career_profiles",
                columns: new[] { "code", "name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_email_verifications_email_created_at",
                table: "email_verifications",
                columns: new[] { "email", "created_at" });

            migrationBuilder.CreateIndex(
                name: "IX_email_verifications_tenant_id",
                table: "email_verifications",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_absence_employee_year",
                table: "employee_absence_requests",
                columns: new[] { "tenant_id", "employee_id", "start_date" });

            migrationBuilder.CreateIndex(
                name: "IX_employee_absence_requests_decided_by",
                table: "employee_absence_requests",
                column: "decided_by");

            migrationBuilder.CreateIndex(
                name: "IX_employee_absence_requests_employee_id",
                table: "employee_absence_requests",
                column: "employee_id");

            migrationBuilder.CreateIndex(
                name: "ix_employee_career_history",
                table: "employee_career_history",
                columns: new[] { "tenant_id", "employee_id", "id" },
                descending: new[] { false, false, true });

            migrationBuilder.CreateIndex(
                name: "IX_employee_career_history_employee_id",
                table: "employee_career_history",
                column: "employee_id");

            migrationBuilder.CreateIndex(
                name: "IX_employee_career_history_recorded_by",
                table: "employee_career_history",
                column: "recorded_by");

            migrationBuilder.CreateIndex(
                name: "ix_employee_certifications_employee",
                table: "employee_certifications",
                columns: new[] { "tenant_id", "employee_id" });

            migrationBuilder.CreateIndex(
                name: "ix_employee_compensations_employee",
                table: "employee_compensations",
                columns: new[] { "tenant_id", "employee_id" });

            migrationBuilder.CreateIndex(
                name: "ix_employee_educations_employee",
                table: "employee_educations",
                columns: new[] { "tenant_id", "employee_id" });

            migrationBuilder.CreateIndex(
                name: "ix_employee_experiences_employee",
                table: "employee_experiences",
                columns: new[] { "tenant_id", "employee_id" });

            migrationBuilder.CreateIndex(
                name: "ix_employee_languages_employee",
                table: "employee_languages",
                columns: new[] { "tenant_id", "employee_id" });

            migrationBuilder.CreateIndex(
                name: "ix_employee_outbox_pending",
                table: "employee_outbox",
                column: "id",
                filter: "(processed_at IS NULL)");

            migrationBuilder.CreateIndex(
                name: "ix_employee_skills_employee",
                table: "employee_skills",
                columns: new[] { "tenant_id", "employee_id" });

            migrationBuilder.CreateIndex(
                name: "IX_employee_skills_skill_id",
                table: "employee_skills",
                column: "skill_id");

            migrationBuilder.CreateIndex(
                name: "uq_employee_skill_master",
                table: "employee_skills",
                columns: new[] { "tenant_id", "employee_id", "skill_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_employees_career",
                table: "employees",
                columns: new[] { "career_profile_id", "career_level_id" });

            migrationBuilder.CreateIndex(
                name: "ix_employees_department_id",
                table: "employees",
                columns: new[] { "tenant_id", "department_id" },
                filter: "(NOT is_deleted)");

            migrationBuilder.CreateIndex(
                name: "ix_employees_discipline_id",
                table: "employees",
                columns: new[] { "tenant_id", "discipline_id" },
                filter: "(NOT is_deleted)");

            migrationBuilder.CreateIndex(
                name: "ix_employees_employment_status",
                table: "employees",
                columns: new[] { "tenant_id", "employment_status" },
                filter: "(NOT is_deleted)");

            migrationBuilder.CreateIndex(
                name: "ix_employees_grade_id",
                table: "employees",
                columns: new[] { "tenant_id", "grade_id" },
                filter: "(NOT is_deleted)");

            migrationBuilder.CreateIndex(
                name: "ix_employees_location_id",
                table: "employees",
                columns: new[] { "tenant_id", "location_id" },
                filter: "(NOT is_deleted)");

            migrationBuilder.CreateIndex(
                name: "ix_employees_manager_employee_id",
                table: "employees",
                columns: new[] { "tenant_id", "manager_employee_id" },
                filter: "(NOT is_deleted)");

            migrationBuilder.CreateIndex(
                name: "IX_employees_tenant_id_designation_id",
                table: "employees",
                columns: new[] { "tenant_id", "designation_id" });

            migrationBuilder.CreateIndex(
                name: "IX_employees_tenant_id_job_title_id",
                table: "employees",
                columns: new[] { "tenant_id", "job_title_id" });

            migrationBuilder.CreateIndex(
                name: "uq_grades_code",
                table: "grades",
                column: "code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "idx_identity_providers_tenant_id",
                table: "identity_providers",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "IX_role_permissions_permission_id",
                table: "role_permissions",
                column: "permission_id");

            migrationBuilder.CreateIndex(
                name: "idx_roles_tenant_id",
                table: "roles",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "uq_skills_code",
                table: "skills",
                column: "code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "idx_team_members_user_id",
                table: "team_members",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "idx_teams_tenant_id",
                table: "teams",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "IX_tenant_invitations_tenant_id",
                table: "tenant_invitations",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ux_tenant_invitations_pending_email",
                table: "tenant_invitations",
                column: "email",
                unique: true,
                filter: "((accepted_at IS NULL) AND (revoked_at IS NULL))");

            migrationBuilder.CreateIndex(
                name: "idx_user_external_identities_user_id",
                table: "user_external_identities",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "idx_user_roles_role_id",
                table: "user_roles",
                column: "role_id");

            migrationBuilder.CreateIndex(
                name: "idx_user_roles_tenant_id",
                table: "user_roles",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "idx_user_sessions_expires_at",
                table: "user_sessions",
                column: "expires_at");

            migrationBuilder.CreateIndex(
                name: "idx_user_sessions_user_id",
                table: "user_sessions",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "idx_users_tenant_id",
                table: "users",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ux_employee_user_tenant",
                table: "users",
                columns: new[] { "tenant_id", "id" },
                unique: true);

            // PostgreSQL expression indexes and trigger functions have no EF model equivalent.
            migrationBuilder.Sql("CREATE UNIQUE INDEX ux_tenants_email_domain ON public.tenants USING btree (lower((email_domain)::text))");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder) =>
            throw new NotSupportedException("Initial schema adoption is forward-only; restore a backup to roll back.");
    }
}
