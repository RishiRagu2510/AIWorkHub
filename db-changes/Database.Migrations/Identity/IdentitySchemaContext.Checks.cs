using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace AIWorkHub.Database.Migrations.Identity;

public partial class IdentitySchemaContext
{
    partial void OnModelCreatingPartial(ModelBuilder modelBuilder)
    {
        // Keep UNIQUE constraints as named alternate keys, not standalone indexes.
        AddUniqueConstraint(modelBuilder, "career_levels", "uq_career_levels_profile_id", ["career_profile_id", "id"]);
        AddUniqueConstraint(modelBuilder, "employee_certifications", "employee_certifications_tenant_id_id_key", ["tenant_id", "id"]);
        AddUniqueConstraint(modelBuilder, "employee_compensations", "employee_compensations_tenant_id_id_key", ["tenant_id", "id"]);
        AddUniqueConstraint(modelBuilder, "employee_educations", "employee_educations_tenant_id_id_key", ["tenant_id", "id"]);
        AddUniqueConstraint(modelBuilder, "employee_experiences", "employee_experiences_tenant_id_id_key", ["tenant_id", "id"]);
        AddUniqueConstraint(modelBuilder, "employee_languages", "employee_languages_tenant_id_id_key", ["tenant_id", "id"]);
        AddUniqueConstraint(modelBuilder, "employee_onboarding_links", "employee_onboarding_links_tenant_id_employee_id_key", ["tenant_id", "employee_id"]);
        AddUniqueConstraint(modelBuilder, "employee_outbox", "employee_outbox_event_id_key", ["event_id"]);
        AddUniqueConstraint(modelBuilder, "employee_references", "employee_references_tenant_id_id_key", ["tenant_id", "id"]);
        AddUniqueConstraint(modelBuilder, "employee_references", "employee_references_tenant_id_kind_name_key", ["tenant_id", "kind", "name"]);
        AddUniqueConstraint(modelBuilder, "employee_skills", "employee_skills_tenant_id_employee_id_skill_name_key", ["tenant_id", "employee_id", "skill_name"]);
        AddUniqueConstraint(modelBuilder, "employee_skills", "employee_skills_tenant_id_id_key", ["tenant_id", "id"]);
        AddUniqueConstraint(modelBuilder, "employees", "employees_tenant_id_employee_code_key", ["tenant_id", "employee_code"]);
        AddUniqueConstraint(modelBuilder, "employees", "employees_tenant_id_id_key", ["tenant_id", "id"]);
        AddUniqueConstraint(modelBuilder, "employees", "employees_tenant_id_user_id_key", ["tenant_id", "user_id"]);
        AddUniqueConstraint(modelBuilder, "permissions", "uq_permissions_code", ["code"]);
        AddUniqueConstraint(modelBuilder, "roles", "uq_roles_tenant_code", ["tenant_id", "code"]);
        AddUniqueConstraint(modelBuilder, "teams", "uq_teams_tenant_code", ["tenant_id", "code"]);
        AddUniqueConstraint(modelBuilder, "tenant_settings", "uq_tenant_settings_tenant", ["tenant_id"]);
        AddUniqueConstraint(modelBuilder, "tenants", "uq_tenants_slug", ["slug"]);
        AddUniqueConstraint(modelBuilder, "user_external_identities", "uq_external_identity", ["identity_provider_id", "external_subject"]);
        AddUniqueConstraint(modelBuilder, "user_sessions", "uq_user_sessions_token_hash", ["session_token_hash"]);
        AddUniqueConstraint(modelBuilder, "users", "uq_users_tenant_email", ["tenant_id", "email"]);

        // Reverse engineering omits CLR-default SQL defaults; retain all database defaults.
        AddDefault(modelBuilder, "career_level_skills", "created_at", "CURRENT_TIMESTAMP");
        AddDefault(modelBuilder, "career_level_skills", "is_active", "true");
        AddDefault(modelBuilder, "career_level_skills", "updated_at", "CURRENT_TIMESTAMP");
        AddDefault(modelBuilder, "career_levels", "created_at", "CURRENT_TIMESTAMP");
        AddDefault(modelBuilder, "career_levels", "is_active", "true");
        AddDefault(modelBuilder, "career_levels", "updated_at", "CURRENT_TIMESTAMP");
        AddDefault(modelBuilder, "career_profiles", "created_at", "CURRENT_TIMESTAMP");
        AddDefault(modelBuilder, "career_profiles", "is_active", "true");
        AddDefault(modelBuilder, "career_profiles", "updated_at", "CURRENT_TIMESTAMP");
        AddDefault(modelBuilder, "email_verifications", "created_at", "now()");
        AddDefault(modelBuilder, "employee_absence_policy", "holidays", "'[]'::jsonb");
        AddDefault(modelBuilder, "employee_absence_policy", "version", "1");
        AddDefault(modelBuilder, "employee_absence_requests", "created_at", "now()");
        AddDefault(modelBuilder, "employee_absence_requests", "status", "'PENDING'::character varying");
        AddDefault(modelBuilder, "employee_absence_requests", "updated_at", "now()");
        AddDefault(modelBuilder, "employee_absence_requests", "version", "1");
        AddDefault(modelBuilder, "employee_career_history", "recorded_at", "CURRENT_TIMESTAMP");
        AddDefault(modelBuilder, "employee_onboarding_links", "created_at", "CURRENT_TIMESTAMP");
        AddDefault(modelBuilder, "employee_outbox", "attempt_count", "0");
        AddDefault(modelBuilder, "employees", "created_at", "CURRENT_TIMESTAMP");
        AddDefault(modelBuilder, "employees", "is_deleted", "false");
        AddDefault(modelBuilder, "employees", "updated_at", "CURRENT_TIMESTAMP");
        AddDefault(modelBuilder, "grades", "created_at", "CURRENT_TIMESTAMP");
        AddDefault(modelBuilder, "grades", "is_active", "true");
        AddDefault(modelBuilder, "grades", "updated_at", "CURRENT_TIMESTAMP");
        AddDefault(modelBuilder, "identity_providers", "created_at", "CURRENT_TIMESTAMP");
        AddDefault(modelBuilder, "identity_providers", "enabled", "true");
        AddDefault(modelBuilder, "identity_providers", "updated_at", "CURRENT_TIMESTAMP");
        AddDefault(modelBuilder, "local_credentials", "created_at", "now()");
        AddDefault(modelBuilder, "local_credentials", "failed_attempts", "0");
        AddDefault(modelBuilder, "local_credentials", "updated_at", "now()");
        AddDefault(modelBuilder, "permissions", "created_at", "CURRENT_TIMESTAMP");
        AddDefault(modelBuilder, "permissions", "updated_at", "CURRENT_TIMESTAMP");
        AddDefault(modelBuilder, "role_permissions", "created_at", "CURRENT_TIMESTAMP");
        AddDefault(modelBuilder, "roles", "created_at", "CURRENT_TIMESTAMP");
        AddDefault(modelBuilder, "roles", "updated_at", "CURRENT_TIMESTAMP");
        AddDefault(modelBuilder, "schema_data_cleanups", "applied_at", "CURRENT_TIMESTAMP");
        AddDefault(modelBuilder, "skills", "created_at", "CURRENT_TIMESTAMP");
        AddDefault(modelBuilder, "skills", "is_active", "true");
        AddDefault(modelBuilder, "skills", "updated_at", "CURRENT_TIMESTAMP");
        AddDefault(modelBuilder, "team_members", "joined_at", "CURRENT_TIMESTAMP");
        AddDefault(modelBuilder, "teams", "created_at", "CURRENT_TIMESTAMP");
        AddDefault(modelBuilder, "teams", "status", "'ACTIVE'::character varying");
        AddDefault(modelBuilder, "teams", "updated_at", "CURRENT_TIMESTAMP");
        AddDefault(modelBuilder, "tenant_invitations", "role_code", "'DEVELOPER'::character varying");
        AddDefault(modelBuilder, "tenant_settings", "created_at", "CURRENT_TIMESTAMP");
        AddDefault(modelBuilder, "tenant_settings", "locale", "'en-US'::character varying");
        AddDefault(modelBuilder, "tenant_settings", "settings", "'{}'::jsonb");
        AddDefault(modelBuilder, "tenant_settings", "timezone", "'UTC'::character varying");
        AddDefault(modelBuilder, "tenant_settings", "updated_at", "CURRENT_TIMESTAMP");
        AddDefault(modelBuilder, "tenants", "created_at", "CURRENT_TIMESTAMP");
        AddDefault(modelBuilder, "tenants", "status", "'ACTIVE'::character varying");
        AddDefault(modelBuilder, "tenants", "updated_at", "CURRENT_TIMESTAMP");
        AddDefault(modelBuilder, "user_external_identities", "created_at", "CURRENT_TIMESTAMP");
        AddDefault(modelBuilder, "user_external_identities", "updated_at", "CURRENT_TIMESTAMP");
        AddDefault(modelBuilder, "user_roles", "assigned_at", "CURRENT_TIMESTAMP");
        AddDefault(modelBuilder, "user_sessions", "created_at", "CURRENT_TIMESTAMP");
        AddDefault(modelBuilder, "user_sessions", "login_method", "'GOOGLE'::character varying");
        AddDefault(modelBuilder, "user_sessions", "updated_at", "CURRENT_TIMESTAMP");
        AddDefault(modelBuilder, "users", "created_at", "CURRENT_TIMESTAMP");
        AddDefault(modelBuilder, "users", "email_verified", "false");
        AddDefault(modelBuilder, "users", "status", "'ACTIVE'::character varying");
        AddDefault(modelBuilder, "users", "updated_at", "CURRENT_TIMESTAMP");

        AddCheck(modelBuilder, "employee_absence_policy", "employee_absence_policy_casual_days_check", "((casual_days >= 0) AND (casual_days <= 366))");
        AddCheck(modelBuilder, "employee_absence_policy", "employee_absence_policy_earned_days_check", "((earned_days >= 0) AND (earned_days <= 366))");
        AddCheck(modelBuilder, "employee_absence_policy", "employee_absence_policy_sick_days_check", "((sick_days >= 0) AND (sick_days <= 366))");
        AddCheck(modelBuilder, "employee_absence_policy", "employee_absence_policy_year_check", "((year >= 2000) AND (year <= 2200))");
        AddCheck(modelBuilder, "employee_absence_requests", "employee_absence_requests_check", "(end_date >= start_date)");
        AddCheck(modelBuilder, "employee_absence_requests", "employee_absence_requests_check1", "(EXTRACT(year FROM start_date) = EXTRACT(year FROM end_date))");
        AddCheck(modelBuilder, "employee_absence_requests", "employee_absence_requests_days_check", "(days > 0)");
        AddCheck(modelBuilder, "employee_absence_requests", "employee_absence_requests_kind_check", "kind IN ('CASUAL', 'SICK', 'EARNED', 'UNPAID', 'WFH')");
        AddCheck(modelBuilder, "employee_absence_requests", "employee_absence_requests_status_check", "status IN ('PENDING', 'APPROVED', 'REJECTED', 'CANCELLED')");
        AddCheck(modelBuilder, "employee_compensations", "employee_compensations_check", "((ctc >= (0)::numeric) AND (bonus >= (0)::numeric))");
        AddCheck(modelBuilder, "employee_compensations", "employee_compensations_check1", "((effective_to IS NULL) OR (effective_to >= effective_from))");
        AddCheck(modelBuilder, "employee_references", "employee_references_kind_check", "kind IN ('DEPARTMENT', 'DISCIPLINE', 'JOB_TITLE', 'DESIGNATION', 'GRADE', 'LOCATION')");
        AddCheck(modelBuilder, "employee_skills", "employee_skills_proficiency_check", "((proficiency >= 1) AND (proficiency <= 5))");
        AddCheck(modelBuilder, "employee_skills", "employee_skills_years_of_experience_check", "((years_of_experience >= (0)::numeric) AND (years_of_experience <= (80)::numeric))");
        AddCheck(modelBuilder, "employees", "ck_employees_career_profile", "((career_level_id IS NULL) OR (career_profile_id IS NOT NULL))");
        AddCheck(modelBuilder, "employees", "employees_check", "((end_date IS NULL) OR (end_date >= joining_date))");
        AddCheck(modelBuilder, "employees", "employees_employment_status_check", "employment_status IN ('ACTIVE', 'ON_LEAVE', 'TERMINATED', 'INACTIVE')");
        AddCheck(modelBuilder, "employees", "employees_employment_type_check", "employment_type IN ('FULL_TIME', 'PART_TIME', 'CONTRACT', 'INTERN')");
        AddCheck(modelBuilder, "identity_providers", "ck_identity_providers_type", "provider_type IN ('GOOGLE', 'MICROSOFT', 'OIDC')");
        AddCheck(modelBuilder, "teams", "ck_teams_status", "status IN ('ACTIVE', 'DISABLED')");
        AddCheck(modelBuilder, "tenant_invitations", "tenant_invitations_role_code_check", "((role_code)::text = 'DEVELOPER'::text)");
        AddCheck(modelBuilder, "tenants", "ck_tenants_status", "status IN ('ACTIVE', 'SUSPENDED', 'DISABLED')");
        AddCheck(modelBuilder, "users", "ck_users_status", "status IN ('ACTIVE', 'SUSPENDED', 'DISABLED')");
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
