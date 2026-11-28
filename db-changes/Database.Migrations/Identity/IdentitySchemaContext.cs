using System;
using System.Collections.Generic;
using AIWorkHub.Database.Migrations.Identity.Entities;
using Microsoft.EntityFrameworkCore;

namespace AIWorkHub.Database.Migrations.Identity;

public partial class IdentitySchemaContext : DbContext
{
    public IdentitySchemaContext(DbContextOptions<IdentitySchemaContext> options)
        : base(options)
    {
    }

    public virtual DbSet<CareerLevel> CareerLevels { get; set; }

    public virtual DbSet<CareerLevelSkill> CareerLevelSkills { get; set; }

    public virtual DbSet<CareerProfile> CareerProfiles { get; set; }

    public virtual DbSet<EmailVerification> EmailVerifications { get; set; }

    public virtual DbSet<Employee> Employees { get; set; }

    public virtual DbSet<EmployeeAbsencePolicy> EmployeeAbsencePolicies { get; set; }

    public virtual DbSet<EmployeeAbsenceRequest> EmployeeAbsenceRequests { get; set; }

    public virtual DbSet<EmployeeCareerHistory> EmployeeCareerHistories { get; set; }

    public virtual DbSet<EmployeeCertification> EmployeeCertifications { get; set; }

    public virtual DbSet<EmployeeCompensation> EmployeeCompensations { get; set; }

    public virtual DbSet<EmployeeEducation> EmployeeEducations { get; set; }

    public virtual DbSet<EmployeeExperience> EmployeeExperiences { get; set; }

    public virtual DbSet<EmployeeLanguage> EmployeeLanguages { get; set; }

    public virtual DbSet<EmployeeOnboardingLink> EmployeeOnboardingLinks { get; set; }

    public virtual DbSet<EmployeeOutbox> EmployeeOutboxes { get; set; }

    public virtual DbSet<EmployeeReference> EmployeeReferences { get; set; }

    public virtual DbSet<EmployeeSkill> EmployeeSkills { get; set; }

    public virtual DbSet<Grade> Grades { get; set; }

    public virtual DbSet<IdentityProvider> IdentityProviders { get; set; }

    public virtual DbSet<LocalCredential> LocalCredentials { get; set; }

    public virtual DbSet<Permission> Permissions { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<RolePermission> RolePermissions { get; set; }

    public virtual DbSet<SchemaDataCleanup> SchemaDataCleanups { get; set; }

    public virtual DbSet<Skill> Skills { get; set; }

    public virtual DbSet<Team> Teams { get; set; }

    public virtual DbSet<TeamMember> TeamMembers { get; set; }

    public virtual DbSet<Tenant> Tenants { get; set; }

    public virtual DbSet<TenantInvitation> TenantInvitations { get; set; }

    public virtual DbSet<TenantSetting> TenantSettings { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<UserExternalIdentity> UserExternalIdentities { get; set; }

    public virtual DbSet<UserRole> UserRoles { get; set; }

    public virtual DbSet<UserSession> UserSessions { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CareerLevel>(entity =>
        {
            entity.ToTable("career_levels");

            entity.HasIndex(e => e.GradeId, "IX_career_levels_grade_id");

            entity.HasIndex(e => new { e.CareerProfileId, e.GradeId }, "uq_career_levels_profile_grade").IsUnique();

            entity.HasIndex(e => new { e.CareerProfileId, e.Id }, "uq_career_levels_profile_id").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CareerProfileId).HasColumnName("career_profile_id");
            entity.Property(e => e.CareerTitle)
                .HasMaxLength(200)
                .HasColumnName("career_title");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("created_at");
            entity.Property(e => e.DisplayOrder).HasColumnName("display_order");
            entity.Property(e => e.GradeId).HasColumnName("grade_id");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.CareerProfile).WithMany(p => p.CareerLevels)
                .HasForeignKey(d => d.CareerProfileId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(d => d.Grade).WithMany(p => p.CareerLevels)
                .HasForeignKey(d => d.GradeId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<CareerLevelSkill>(entity =>
        {
            entity.ToTable("career_level_skills");

            entity.HasIndex(e => e.SkillId, "IX_career_level_skills_skill_id");

            entity.HasIndex(e => new { e.CareerLevelId, e.SkillId }, "uq_career_level_skills_level_skill").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CareerLevelId).HasColumnName("career_level_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("created_at");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.RequiredProficiency).HasColumnName("required_proficiency");
            entity.Property(e => e.SkillId).HasColumnName("skill_id");
            entity.Property(e => e.TargetProficiency).HasColumnName("target_proficiency");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.CareerLevel).WithMany(p => p.CareerLevelSkills)
                .HasForeignKey(d => d.CareerLevelId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(d => d.Skill).WithMany(p => p.CareerLevelSkills)
                .HasForeignKey(d => d.SkillId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<CareerProfile>(entity =>
        {
            entity.ToTable("career_profiles");

            entity.HasIndex(e => e.Code, "IX_career_profiles_code");

            entity.HasIndex(e => new { e.Code, e.Name }, "uq_career_profiles_code_name").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Code)
                .HasMaxLength(100)
                .HasColumnName("code");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("created_at");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.Name)
                .HasMaxLength(200)
                .HasColumnName("name");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("updated_at");
        });

        modelBuilder.Entity<EmailVerification>(entity =>
        {
            entity.HasKey(e => e.TokenHash).HasName("email_verifications_pkey");

            entity.ToTable("email_verifications");

            entity.HasIndex(e => new { e.Email, e.CreatedAt }, "ix_email_verifications_email_created_at");

            entity.Property(e => e.TokenHash)
                .HasMaxLength(64)
                .HasColumnName("token_hash");
            entity.Property(e => e.ConsumedAt).HasColumnName("consumed_at");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.DisplayName)
                .HasMaxLength(200)
                .HasColumnName("display_name");
            entity.Property(e => e.Email)
                .HasMaxLength(320)
                .HasColumnName("email");
            entity.Property(e => e.ExpiresAt).HasColumnName("expires_at");
            entity.Property(e => e.TenantId).HasColumnName("tenant_id");

            entity.HasOne(d => d.Tenant).WithMany(p => p.EmailVerifications)
                .HasForeignKey(d => d.TenantId)
                .HasConstraintName("email_verifications_tenant_id_fkey");
        });

        modelBuilder.Entity<Employee>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("employees_pkey");

            entity.ToTable("employees");

            entity.HasIndex(e => new { e.TenantId, e.EmployeeCode }, "employees_tenant_id_employee_code_key").IsUnique();

            entity.HasIndex(e => new { e.TenantId, e.Id }, "employees_tenant_id_id_key").IsUnique();

            entity.HasIndex(e => new { e.TenantId, e.UserId }, "employees_tenant_id_user_id_key").IsUnique();

            entity.HasIndex(e => new { e.CareerProfileId, e.CareerLevelId }, "ix_employees_career");

            entity.HasIndex(e => new { e.TenantId, e.DepartmentId }, "ix_employees_department_id").HasFilter("(NOT is_deleted)");

            entity.HasIndex(e => new { e.TenantId, e.DisciplineId }, "ix_employees_discipline_id").HasFilter("(NOT is_deleted)");

            entity.HasIndex(e => new { e.TenantId, e.EmploymentStatus }, "ix_employees_employment_status").HasFilter("(NOT is_deleted)");

            entity.HasIndex(e => new { e.TenantId, e.GradeId }, "ix_employees_grade_id").HasFilter("(NOT is_deleted)");

            entity.HasIndex(e => new { e.TenantId, e.LocationId }, "ix_employees_location_id").HasFilter("(NOT is_deleted)");

            entity.HasIndex(e => new { e.TenantId, e.ManagerEmployeeId }, "ix_employees_manager_employee_id").HasFilter("(NOT is_deleted)");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.AadharNumber)
                .HasMaxLength(50)
                .HasColumnName("aadhar_number");
            entity.Property(e => e.CareerLevelId).HasColumnName("career_level_id");
            entity.Property(e => e.CareerProfileId).HasColumnName("career_profile_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("created_at");
            entity.Property(e => e.DepartmentId).HasColumnName("department_id");
            entity.Property(e => e.DesignationId).HasColumnName("designation_id");
            entity.Property(e => e.DisciplineId).HasColumnName("discipline_id");
            entity.Property(e => e.EmergencyContactName)
                .HasMaxLength(200)
                .HasColumnName("emergency_contact_name");
            entity.Property(e => e.EmergencyContactPhone)
                .HasMaxLength(50)
                .HasColumnName("emergency_contact_phone");
            entity.Property(e => e.EmergencyContactRelation)
                .HasMaxLength(100)
                .HasColumnName("emergency_contact_relation");
            entity.Property(e => e.EmployeeCode)
                .HasMaxLength(4000)
                .HasColumnName("employee_code");
            entity.Property(e => e.EmploymentStatus)
                .HasMaxLength(4000)
                .HasColumnName("employment_status");
            entity.Property(e => e.EmploymentType)
                .HasMaxLength(4000)
                .HasColumnName("employment_type");
            entity.Property(e => e.EndDate).HasColumnName("end_date");
            entity.Property(e => e.FirstName)
                .HasMaxLength(4000)
                .HasColumnName("first_name");
            entity.Property(e => e.GradeId).HasColumnName("grade_id");
            entity.Property(e => e.IsDeleted).HasColumnName("is_deleted");
            entity.Property(e => e.JobTitleId).HasColumnName("job_title_id");
            entity.Property(e => e.JoiningDate).HasColumnName("joining_date");
            entity.Property(e => e.LastName)
                .HasMaxLength(4000)
                .HasColumnName("last_name");
            entity.Property(e => e.LocationId).HasColumnName("location_id");
            entity.Property(e => e.ManagerEmployeeId).HasColumnName("manager_employee_id");
            entity.Property(e => e.PermanentAddress)
                .HasMaxLength(1000)
                .HasColumnName("permanent_address");
            entity.Property(e => e.Phone)
                .HasMaxLength(4000)
                .HasColumnName("phone");
            entity.Property(e => e.PreferredName)
                .HasMaxLength(4000)
                .HasColumnName("preferred_name");
            entity.Property(e => e.ProfilePhotoUrl)
                .HasMaxLength(4000)
                .HasColumnName("profile_photo_url");
            entity.Property(e => e.TenantId).HasColumnName("tenant_id");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("updated_at");
            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.WorkAddress)
                .HasMaxLength(1000)
                .HasColumnName("work_address");
            entity.Property(e => e.WorkEmail)
                .HasMaxLength(4000)
                .HasColumnName("work_email");

            entity.HasOne(d => d.CareerProfile).WithMany(p => p.Employees)
                .HasForeignKey(d => d.CareerProfileId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(d => d.Tenant).WithMany(p => p.Employees)
                .HasForeignKey(d => d.TenantId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("employees_tenant_id_fkey");

            entity.HasOne(d => d.CareerLevel).WithMany(p => p.Employees)
                .HasPrincipalKey(p => new { p.CareerProfileId, p.Id })
                .HasForeignKey(d => new { d.CareerProfileId, d.CareerLevelId })
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(d => d.EmployeeReference).WithMany(p => p.EmployeeEmployeeReferences)
                .HasPrincipalKey(p => new { p.TenantId, p.Id })
                .HasForeignKey(d => new { d.TenantId, d.DepartmentId })
                .HasConstraintName("fk_employees_department_id");

            entity.HasOne(d => d.EmployeeReferenceNavigation).WithMany(p => p.EmployeeEmployeeReferenceNavigations)
                .HasPrincipalKey(p => new { p.TenantId, p.Id })
                .HasForeignKey(d => new { d.TenantId, d.DesignationId })
                .HasConstraintName("fk_employees_designation_id");

            entity.HasOne(d => d.EmployeeReference1).WithMany(p => p.EmployeeEmployeeReference1s)
                .HasPrincipalKey(p => new { p.TenantId, p.Id })
                .HasForeignKey(d => new { d.TenantId, d.DisciplineId })
                .HasConstraintName("fk_employees_discipline_id");

            entity.HasOne(d => d.EmployeeReference2).WithMany(p => p.EmployeeEmployeeReference2s)
                .HasPrincipalKey(p => new { p.TenantId, p.Id })
                .HasForeignKey(d => new { d.TenantId, d.GradeId })
                .HasConstraintName("fk_employees_grade_id");

            entity.HasOne(d => d.EmployeeReference3).WithMany(p => p.EmployeeEmployeeReference3s)
                .HasPrincipalKey(p => new { p.TenantId, p.Id })
                .HasForeignKey(d => new { d.TenantId, d.JobTitleId })
                .HasConstraintName("fk_employees_job_title_id");

            entity.HasOne(d => d.EmployeeReference4).WithMany(p => p.EmployeeEmployeeReference4s)
                .HasPrincipalKey(p => new { p.TenantId, p.Id })
                .HasForeignKey(d => new { d.TenantId, d.LocationId })
                .HasConstraintName("fk_employees_location_id");

            entity.HasOne(d => d.EmployeeNavigation).WithMany(p => p.InverseEmployeeNavigation)
                .HasPrincipalKey(p => new { p.TenantId, p.Id })
                .HasForeignKey(d => new { d.TenantId, d.ManagerEmployeeId })
                .HasConstraintName("fk_employees_manager_employee_id");

            entity.HasOne(d => d.User).WithOne(p => p.Employee)
                .HasPrincipalKey<User>(p => new { p.TenantId, p.Id })
                .HasForeignKey<Employee>(d => new { d.TenantId, d.UserId })
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("employees_tenant_id_user_id_fkey");
        });

        modelBuilder.Entity<EmployeeAbsencePolicy>(entity =>
        {
            entity.HasKey(e => new { e.TenantId, e.Year }).HasName("employee_absence_policy_pkey");

            entity.ToTable("employee_absence_policy");

            entity.Property(e => e.TenantId).HasColumnName("tenant_id");
            entity.Property(e => e.Year).HasColumnName("year");
            entity.Property(e => e.CasualDays).HasColumnName("casual_days");
            entity.Property(e => e.EarnedDays).HasColumnName("earned_days");
            entity.Property(e => e.Holidays)
                .HasDefaultValueSql("'[]'::jsonb")
                .HasColumnType("jsonb")
                .HasColumnName("holidays");
            entity.Property(e => e.SickDays).HasColumnName("sick_days");
            entity.Property(e => e.Version)
                .HasDefaultValue(1)
                .HasColumnName("version");

            entity.HasOne(d => d.Tenant).WithMany(p => p.EmployeeAbsencePolicies)
                .HasForeignKey(d => d.TenantId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("employee_absence_policy_tenant_id_fkey");
        });

        modelBuilder.Entity<EmployeeAbsenceRequest>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("employee_absence_requests_pkey");

            entity.ToTable("employee_absence_requests");

            entity.HasIndex(e => new { e.TenantId, e.EmployeeId, e.StartDate }, "ix_absence_employee_year");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.Days).HasColumnName("days");
            entity.Property(e => e.DecidedBy).HasColumnName("decided_by");
            entity.Property(e => e.DecisionNote)
                .HasMaxLength(1000)
                .HasColumnName("decision_note");
            entity.Property(e => e.EmployeeId).HasColumnName("employee_id");
            entity.Property(e => e.EndDate).HasColumnName("end_date");
            entity.Property(e => e.Kind)
                .HasMaxLength(20)
                .HasColumnName("kind");
            entity.Property(e => e.Reason)
                .HasMaxLength(1000)
                .HasColumnName("reason");
            entity.Property(e => e.StartDate).HasColumnName("start_date");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValueSql("'PENDING'::character varying")
                .HasColumnName("status");
            entity.Property(e => e.TenantId).HasColumnName("tenant_id");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("updated_at");
            entity.Property(e => e.Version)
                .HasDefaultValue(1)
                .HasColumnName("version");

            entity.HasOne(d => d.DecidedByNavigation).WithMany(p => p.EmployeeAbsenceRequests)
                .HasForeignKey(d => d.DecidedBy)
                .HasConstraintName("employee_absence_requests_decided_by_fkey");

            entity.HasOne(d => d.Employee).WithMany(p => p.EmployeeAbsenceRequests)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("employee_absence_requests_employee_id_fkey");

            entity.HasOne(d => d.Tenant).WithMany(p => p.EmployeeAbsenceRequests)
                .HasForeignKey(d => d.TenantId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("employee_absence_requests_tenant_id_fkey");
        });

        modelBuilder.Entity<EmployeeCareerHistory>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("employee_career_history_pkey");

            entity.ToTable("employee_career_history");

            entity.HasIndex(e => new { e.TenantId, e.EmployeeId, e.Id }, "ix_employee_career_history").IsDescending(false, false, true);

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.ChangeType)
                .HasMaxLength(30)
                .HasColumnName("change_type");
            entity.Property(e => e.EffectiveDate).HasColumnName("effective_date");
            entity.Property(e => e.EmployeeId).HasColumnName("employee_id");
            entity.Property(e => e.Note)
                .HasMaxLength(1000)
                .HasColumnName("note");
            entity.Property(e => e.RecordedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("recorded_at");
            entity.Property(e => e.RecordedBy).HasColumnName("recorded_by");
            entity.Property(e => e.Snapshot)
                .HasColumnType("jsonb")
                .HasColumnName("snapshot");
            entity.Property(e => e.TenantId).HasColumnName("tenant_id");

            entity.HasOne(d => d.Employee).WithMany(p => p.EmployeeCareerHistories)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("employee_career_history_employee_id_fkey");

            entity.HasOne(d => d.RecordedByNavigation).WithMany(p => p.EmployeeCareerHistories)
                .HasForeignKey(d => d.RecordedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("employee_career_history_recorded_by_fkey");

            entity.HasOne(d => d.Tenant).WithMany(p => p.EmployeeCareerHistories)
                .HasForeignKey(d => d.TenantId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("employee_career_history_tenant_id_fkey");
        });

        modelBuilder.Entity<EmployeeCertification>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("employee_certifications_pkey");

            entity.ToTable("employee_certifications");

            entity.HasIndex(e => new { e.TenantId, e.Id }, "employee_certifications_tenant_id_id_key").IsUnique();

            entity.HasIndex(e => new { e.TenantId, e.EmployeeId }, "ix_employee_certifications_employee");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.CredentialId)
                .HasMaxLength(200)
                .HasColumnName("credential_id");
            entity.Property(e => e.CredentialUrl)
                .HasMaxLength(4000)
                .HasColumnName("credential_url");
            entity.Property(e => e.EmployeeId).HasColumnName("employee_id");
            entity.Property(e => e.ExpiryDate).HasColumnName("expiry_date");
            entity.Property(e => e.IssuedDate).HasColumnName("issued_date");
            entity.Property(e => e.Issuer)
                .HasMaxLength(4000)
                .HasColumnName("issuer");
            entity.Property(e => e.Name)
                .HasMaxLength(4000)
                .HasColumnName("name");
            entity.Property(e => e.TenantId).HasColumnName("tenant_id");

            entity.HasOne(d => d.Tenant).WithMany(p => p.EmployeeCertifications)
                .HasForeignKey(d => d.TenantId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("employee_certifications_tenant_id_fkey");

            entity.HasOne(d => d.Employee).WithMany(p => p.EmployeeCertifications)
                .HasPrincipalKey(p => new { p.TenantId, p.Id })
                .HasForeignKey(d => new { d.TenantId, d.EmployeeId })
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("employee_certifications_tenant_id_employee_id_fkey");
        });

        modelBuilder.Entity<EmployeeCompensation>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("employee_compensations_pkey");

            entity.ToTable("employee_compensations");

            entity.HasIndex(e => new { e.TenantId, e.Id }, "employee_compensations_tenant_id_id_key").IsUnique();

            entity.HasIndex(e => new { e.TenantId, e.EmployeeId }, "ix_employee_compensations_employee");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.Bonus)
                .HasPrecision(18, 2)
                .HasColumnName("bonus");
            entity.Property(e => e.Ctc)
                .HasPrecision(18, 2)
                .HasColumnName("ctc");
            entity.Property(e => e.Currency)
                .HasMaxLength(4000)
                .HasColumnName("currency");
            entity.Property(e => e.EffectiveFrom).HasColumnName("effective_from");
            entity.Property(e => e.EffectiveTo).HasColumnName("effective_to");
            entity.Property(e => e.EmployeeId).HasColumnName("employee_id");
            entity.Property(e => e.TenantId).HasColumnName("tenant_id");

            entity.HasOne(d => d.Tenant).WithMany(p => p.EmployeeCompensations)
                .HasForeignKey(d => d.TenantId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("employee_compensations_tenant_id_fkey");

            entity.HasOne(d => d.Employee).WithMany(p => p.EmployeeCompensations)
                .HasPrincipalKey(p => new { p.TenantId, p.Id })
                .HasForeignKey(d => new { d.TenantId, d.EmployeeId })
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("employee_compensations_tenant_id_employee_id_fkey");
        });

        modelBuilder.Entity<EmployeeEducation>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("employee_educations_pkey");

            entity.ToTable("employee_educations");

            entity.HasIndex(e => new { e.TenantId, e.Id }, "employee_educations_tenant_id_id_key").IsUnique();

            entity.HasIndex(e => new { e.TenantId, e.EmployeeId }, "ix_employee_educations_employee");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.EmployeeId).HasColumnName("employee_id");
            entity.Property(e => e.EndDate).HasColumnName("end_date");
            entity.Property(e => e.FieldOfStudy)
                .HasMaxLength(200)
                .HasColumnName("field_of_study");
            entity.Property(e => e.Institution)
                .HasMaxLength(4000)
                .HasColumnName("institution");
            entity.Property(e => e.Qualification)
                .HasMaxLength(4000)
                .HasColumnName("qualification");
            entity.Property(e => e.StartDate).HasColumnName("start_date");
            entity.Property(e => e.TenantId).HasColumnName("tenant_id");

            entity.HasOne(d => d.Tenant).WithMany(p => p.EmployeeEducations)
                .HasForeignKey(d => d.TenantId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("employee_educations_tenant_id_fkey");

            entity.HasOne(d => d.Employee).WithMany(p => p.EmployeeEducations)
                .HasPrincipalKey(p => new { p.TenantId, p.Id })
                .HasForeignKey(d => new { d.TenantId, d.EmployeeId })
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("employee_educations_tenant_id_employee_id_fkey");
        });

        modelBuilder.Entity<EmployeeExperience>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("employee_experiences_pkey");

            entity.ToTable("employee_experiences");

            entity.HasIndex(e => new { e.TenantId, e.Id }, "employee_experiences_tenant_id_id_key").IsUnique();

            entity.HasIndex(e => new { e.TenantId, e.EmployeeId }, "ix_employee_experiences_employee");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.Company)
                .HasMaxLength(4000)
                .HasColumnName("company");
            entity.Property(e => e.Description)
                .HasMaxLength(4000)
                .HasColumnName("description");
            entity.Property(e => e.EmployeeId).HasColumnName("employee_id");
            entity.Property(e => e.EndDate).HasColumnName("end_date");
            entity.Property(e => e.StartDate).HasColumnName("start_date");
            entity.Property(e => e.TenantId).HasColumnName("tenant_id");
            entity.Property(e => e.Title)
                .HasMaxLength(4000)
                .HasColumnName("title");

            entity.HasOne(d => d.Tenant).WithMany(p => p.EmployeeExperiences)
                .HasForeignKey(d => d.TenantId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("employee_experiences_tenant_id_fkey");

            entity.HasOne(d => d.Employee).WithMany(p => p.EmployeeExperiences)
                .HasPrincipalKey(p => new { p.TenantId, p.Id })
                .HasForeignKey(d => new { d.TenantId, d.EmployeeId })
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("employee_experiences_tenant_id_employee_id_fkey");
        });

        modelBuilder.Entity<EmployeeLanguage>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("employee_languages_pkey");

            entity.ToTable("employee_languages");

            entity.HasIndex(e => new { e.TenantId, e.Id }, "employee_languages_tenant_id_id_key").IsUnique();

            entity.HasIndex(e => new { e.TenantId, e.EmployeeId }, "ix_employee_languages_employee");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.EmployeeId).HasColumnName("employee_id");
            entity.Property(e => e.Name)
                .HasMaxLength(4000)
                .HasColumnName("name");
            entity.Property(e => e.Proficiency)
                .HasMaxLength(4000)
                .HasColumnName("proficiency");
            entity.Property(e => e.TenantId).HasColumnName("tenant_id");

            entity.HasOne(d => d.Tenant).WithMany(p => p.EmployeeLanguages)
                .HasForeignKey(d => d.TenantId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("employee_languages_tenant_id_fkey");

            entity.HasOne(d => d.Employee).WithMany(p => p.EmployeeLanguages)
                .HasPrincipalKey(p => new { p.TenantId, p.Id })
                .HasForeignKey(d => new { d.TenantId, d.EmployeeId })
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("employee_languages_tenant_id_employee_id_fkey");
        });

        modelBuilder.Entity<EmployeeOnboardingLink>(entity =>
        {
            entity.HasKey(e => new { e.TenantId, e.IssueId }).HasName("employee_onboarding_links_pkey");

            entity.ToTable("employee_onboarding_links");

            entity.HasIndex(e => new { e.TenantId, e.EmployeeId }, "employee_onboarding_links_tenant_id_employee_id_key").IsUnique();

            entity.Property(e => e.TenantId).HasColumnName("tenant_id");
            entity.Property(e => e.IssueId).HasColumnName("issue_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("created_at");
            entity.Property(e => e.EmployeeId).HasColumnName("employee_id");

            entity.HasOne(d => d.Tenant).WithMany(p => p.EmployeeOnboardingLinks)
                .HasForeignKey(d => d.TenantId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("employee_onboarding_links_tenant_id_fkey");

            entity.HasOne(d => d.Employee).WithOne(p => p.EmployeeOnboardingLink)
                .HasPrincipalKey<Employee>(p => new { p.TenantId, p.Id })
                .HasForeignKey<EmployeeOnboardingLink>(d => new { d.TenantId, d.EmployeeId })
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("employee_onboarding_links_tenant_id_employee_id_fkey");
        });

        modelBuilder.Entity<EmployeeOutbox>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("employee_outbox_pkey");

            entity.ToTable("employee_outbox");

            entity.HasIndex(e => e.EventId, "employee_outbox_event_id_key").IsUnique();

            entity.HasIndex(e => e.Id, "ix_employee_outbox_pending").HasFilter("(processed_at IS NULL)");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.AttemptCount).HasColumnName("attempt_count");
            entity.Property(e => e.EventId).HasColumnName("event_id");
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
        });

        modelBuilder.Entity<EmployeeReference>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("employee_references_pkey");

            entity.ToTable("employee_references");

            entity.HasIndex(e => new { e.TenantId, e.Id }, "employee_references_tenant_id_id_key").IsUnique();

            entity.HasIndex(e => new { e.TenantId, e.Kind, e.Name }, "employee_references_tenant_id_kind_name_key").IsUnique();

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.Kind)
                .HasMaxLength(4000)
                .HasColumnName("kind");
            entity.Property(e => e.Name)
                .HasMaxLength(4000)
                .HasColumnName("name");
            entity.Property(e => e.TenantId).HasColumnName("tenant_id");

            entity.HasOne(d => d.Tenant).WithMany(p => p.EmployeeReferences)
                .HasForeignKey(d => d.TenantId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("employee_references_tenant_id_fkey");
        });

        modelBuilder.Entity<EmployeeSkill>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("employee_skills_pkey");

            entity.ToTable("employee_skills");

            entity.HasIndex(e => e.SkillId, "IX_employee_skills_skill_id");

            entity.HasIndex(e => new { e.TenantId, e.EmployeeId, e.SkillName }, "employee_skills_tenant_id_employee_id_skill_name_key").IsUnique();

            entity.HasIndex(e => new { e.TenantId, e.Id }, "employee_skills_tenant_id_id_key").IsUnique();

            entity.HasIndex(e => new { e.TenantId, e.EmployeeId }, "ix_employee_skills_employee");

            entity.HasIndex(e => new { e.TenantId, e.EmployeeId, e.SkillId }, "uq_employee_skill_master").IsUnique();

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.Category)
                .HasMaxLength(4000)
                .HasColumnName("category");
            entity.Property(e => e.EmployeeId).HasColumnName("employee_id");
            entity.Property(e => e.LastUsedDate).HasColumnName("last_used_date");
            entity.Property(e => e.Proficiency).HasColumnName("proficiency");
            entity.Property(e => e.SkillId).HasColumnName("skill_id");
            entity.Property(e => e.SkillName)
                .HasMaxLength(4000)
                .HasColumnName("skill_name");
            entity.Property(e => e.TenantId).HasColumnName("tenant_id");
            entity.Property(e => e.YearsOfExperience)
                .HasPrecision(18, 2)
                .HasColumnName("years_of_experience");

            entity.HasOne(d => d.Skill).WithMany(p => p.EmployeeSkills)
                .HasForeignKey(d => d.SkillId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("employee_skills_skill_id_fkey");

            entity.HasOne(d => d.Tenant).WithMany(p => p.EmployeeSkills)
                .HasForeignKey(d => d.TenantId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("employee_skills_tenant_id_fkey");

            entity.HasOne(d => d.Employee).WithMany(p => p.EmployeeSkills)
                .HasPrincipalKey(p => new { p.TenantId, p.Id })
                .HasForeignKey(d => new { d.TenantId, d.EmployeeId })
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("employee_skills_tenant_id_employee_id_fkey");
        });

        modelBuilder.Entity<Grade>(entity =>
        {
            entity.ToTable("grades");

            entity.HasIndex(e => e.Code, "uq_grades_code").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Code)
                .HasMaxLength(100)
                .HasColumnName("code");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("created_at");
            entity.Property(e => e.DisplayOrder).HasColumnName("display_order");
            entity.Property(e => e.Family)
                .HasMaxLength(100)
                .HasColumnName("family");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.Name)
                .HasMaxLength(200)
                .HasColumnName("name");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("updated_at");
        });

        modelBuilder.Entity<IdentityProvider>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("identity_providers_pkey");

            entity.ToTable("identity_providers");

            entity.HasIndex(e => e.TenantId, "idx_identity_providers_tenant_id");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.Authority)
                .HasMaxLength(500)
                .HasColumnName("authority");
            entity.Property(e => e.ClientId)
                .HasMaxLength(500)
                .HasColumnName("client_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("created_at");
            entity.Property(e => e.Enabled)
                .HasDefaultValue(true)
                .HasColumnName("enabled");
            entity.Property(e => e.ProviderName)
                .HasMaxLength(100)
                .HasColumnName("provider_name");
            entity.Property(e => e.ProviderType)
                .HasMaxLength(30)
                .HasColumnName("provider_type");
            entity.Property(e => e.TenantId).HasColumnName("tenant_id");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.Tenant).WithMany(p => p.IdentityProviders)
                .HasForeignKey(d => d.TenantId)
                .HasConstraintName("fk_identity_providers_tenant");
        });

        modelBuilder.Entity<LocalCredential>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("local_credentials_pkey");

            entity.ToTable("local_credentials");

            entity.Property(e => e.UserId)
                .ValueGeneratedNever()
                .HasColumnName("user_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.FailedAttempts).HasColumnName("failed_attempts");
            entity.Property(e => e.LockedUntil).HasColumnName("locked_until");
            entity.Property(e => e.PasswordHash)
                .HasMaxLength(512)
                .HasColumnName("password_hash");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.User).WithOne(p => p.LocalCredential)
                .HasForeignKey<LocalCredential>(d => d.UserId)
                .HasConstraintName("local_credentials_user_id_fkey");
        });

        modelBuilder.Entity<Permission>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("permissions_pkey");

            entity.ToTable("permissions");

            entity.HasIndex(e => e.Code, "uq_permissions_code").IsUnique();

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.Code)
                .HasMaxLength(150)
                .HasColumnName("code");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("created_at");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.Name)
                .HasMaxLength(200)
                .HasColumnName("name");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("updated_at");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("roles_pkey");

            entity.ToTable("roles");

            entity.HasIndex(e => e.TenantId, "idx_roles_tenant_id");

            entity.HasIndex(e => new { e.TenantId, e.Code }, "uq_roles_tenant_code").IsUnique();

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.Code)
                .HasMaxLength(100)
                .HasColumnName("code");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("created_at");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.Name)
                .HasMaxLength(150)
                .HasColumnName("name");
            entity.Property(e => e.TenantId).HasColumnName("tenant_id");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.Tenant).WithMany(p => p.Roles)
                .HasForeignKey(d => d.TenantId)
                .HasConstraintName("fk_roles_tenant");
        });

        modelBuilder.Entity<RolePermission>(entity =>
        {
            entity.HasKey(e => new { e.RoleId, e.PermissionId }).HasName("pk_role_permissions");

            entity.ToTable("role_permissions");

            entity.Property(e => e.RoleId).HasColumnName("role_id");
            entity.Property(e => e.PermissionId).HasColumnName("permission_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("created_at");

            entity.HasOne(d => d.Permission).WithMany(p => p.RolePermissions)
                .HasForeignKey(d => d.PermissionId)
                .HasConstraintName("fk_role_permissions_permission");

            entity.HasOne(d => d.Role).WithMany(p => p.RolePermissions)
                .HasForeignKey(d => d.RoleId)
                .HasConstraintName("fk_role_permissions_role");
        });

        modelBuilder.Entity<SchemaDataCleanup>(entity =>
        {
            entity.HasKey(e => e.Name).HasName("schema_data_cleanups_pkey");

            entity.ToTable("schema_data_cleanups");

            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
            entity.Property(e => e.AppliedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("applied_at");
        });

        modelBuilder.Entity<Skill>(entity =>
        {
            entity.ToTable("skills");

            entity.HasIndex(e => e.Code, "uq_skills_code").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Category)
                .HasMaxLength(100)
                .HasColumnName("category");
            entity.Property(e => e.Code)
                .HasMaxLength(100)
                .HasColumnName("code");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("created_at");
            entity.Property(e => e.Description)
                .HasMaxLength(4000)
                .HasColumnName("description");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.Name)
                .HasMaxLength(200)
                .HasColumnName("name");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("updated_at");
        });

        modelBuilder.Entity<Team>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("teams_pkey");

            entity.ToTable("teams");

            entity.HasIndex(e => e.TenantId, "idx_teams_tenant_id");

            entity.HasIndex(e => new { e.TenantId, e.Code }, "uq_teams_tenant_code").IsUnique();

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.Code)
                .HasMaxLength(100)
                .HasColumnName("code");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("created_at");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.Name)
                .HasMaxLength(150)
                .HasColumnName("name");
            entity.Property(e => e.Status)
                .HasMaxLength(30)
                .HasDefaultValueSql("'ACTIVE'::character varying")
                .HasColumnName("status");
            entity.Property(e => e.TenantId).HasColumnName("tenant_id");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.Tenant).WithMany(p => p.Teams)
                .HasForeignKey(d => d.TenantId)
                .HasConstraintName("fk_teams_tenant");
        });

        modelBuilder.Entity<TeamMember>(entity =>
        {
            entity.HasKey(e => new { e.TeamId, e.UserId }).HasName("pk_team_members");

            entity.ToTable("team_members");

            entity.HasIndex(e => e.UserId, "idx_team_members_user_id");

            entity.Property(e => e.TeamId).HasColumnName("team_id");
            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.JoinedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("joined_at");

            entity.HasOne(d => d.Team).WithMany(p => p.TeamMembers)
                .HasForeignKey(d => d.TeamId)
                .HasConstraintName("fk_team_members_team");

            entity.HasOne(d => d.User).WithMany(p => p.TeamMembers)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("fk_team_members_user");
        });

        modelBuilder.Entity<Tenant>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("tenants_pkey");

            entity.ToTable("tenants");

            entity.HasIndex(e => e.Slug, "uq_tenants_slug").IsUnique();

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("created_at");
            entity.Property(e => e.EmailDomain)
                .HasMaxLength(253)
                .HasColumnName("email_domain");
            entity.Property(e => e.Name)
                .HasMaxLength(200)
                .HasColumnName("name");
            entity.Property(e => e.Slug)
                .HasMaxLength(100)
                .HasColumnName("slug");
            entity.Property(e => e.Status)
                .HasMaxLength(30)
                .HasDefaultValueSql("'ACTIVE'::character varying")
                .HasColumnName("status");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("updated_at");
        });

        modelBuilder.Entity<TenantInvitation>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("tenant_invitations_pkey");

            entity.ToTable("tenant_invitations");

            entity.HasIndex(e => e.Email, "ux_tenant_invitations_pending_email")
                .IsUnique()
                .HasFilter("((accepted_at IS NULL) AND (revoked_at IS NULL))");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.AcceptedAt).HasColumnName("accepted_at");
            entity.Property(e => e.CreatedAt).HasColumnName("created_at");
            entity.Property(e => e.Email)
                .HasMaxLength(320)
                .HasColumnName("email");
            entity.Property(e => e.ExpiresAt).HasColumnName("expires_at");
            entity.Property(e => e.InvitedByUserId).HasColumnName("invited_by_user_id");
            entity.Property(e => e.RevokedAt).HasColumnName("revoked_at");
            entity.Property(e => e.RoleCode)
                .HasMaxLength(50)
                .HasDefaultValueSql("'DEVELOPER'::character varying")
                .HasColumnName("role_code");
            entity.Property(e => e.TenantId).HasColumnName("tenant_id");

            entity.HasOne(d => d.Tenant).WithMany(p => p.TenantInvitations)
                .HasForeignKey(d => d.TenantId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("tenant_invitations_tenant_id_fkey");
        });

        modelBuilder.Entity<TenantSetting>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("tenant_settings_pkey");

            entity.ToTable("tenant_settings");

            entity.HasIndex(e => e.TenantId, "uq_tenant_settings_tenant").IsUnique();

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("created_at");
            entity.Property(e => e.Locale)
                .HasMaxLength(20)
                .HasDefaultValueSql("'en-US'::character varying")
                .HasColumnName("locale");
            entity.Property(e => e.Settings)
                .HasDefaultValueSql("'{}'::jsonb")
                .HasColumnType("jsonb")
                .HasColumnName("settings");
            entity.Property(e => e.TenantId).HasColumnName("tenant_id");
            entity.Property(e => e.Timezone)
                .HasMaxLength(100)
                .HasDefaultValueSql("'UTC'::character varying")
                .HasColumnName("timezone");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.Tenant).WithOne(p => p.TenantSetting)
                .HasForeignKey<TenantSetting>(d => d.TenantId)
                .HasConstraintName("fk_tenant_settings_tenant");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("users_pkey");

            entity.ToTable("users");

            entity.HasIndex(e => e.TenantId, "idx_users_tenant_id");

            entity.HasIndex(e => new { e.TenantId, e.Email }, "uq_users_tenant_email").IsUnique();

            entity.HasIndex(e => new { e.TenantId, e.Id }, "ux_employee_user_tenant").IsUnique();

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("created_at");
            entity.Property(e => e.DisplayName)
                .HasMaxLength(200)
                .HasColumnName("display_name");
            entity.Property(e => e.Email)
                .HasMaxLength(320)
                .HasColumnName("email");
            entity.Property(e => e.EmailVerified).HasColumnName("email_verified");
            entity.Property(e => e.LastLoginAt).HasColumnName("last_login_at");
            entity.Property(e => e.Status)
                .HasMaxLength(30)
                .HasDefaultValueSql("'ACTIVE'::character varying")
                .HasColumnName("status");
            entity.Property(e => e.TenantId).HasColumnName("tenant_id");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.Tenant).WithMany(p => p.Users)
                .HasForeignKey(d => d.TenantId)
                .HasConstraintName("fk_users_tenant");
        });

        modelBuilder.Entity<UserExternalIdentity>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("user_external_identities_pkey");

            entity.ToTable("user_external_identities");

            entity.HasIndex(e => e.UserId, "idx_user_external_identities_user_id");

            entity.HasIndex(e => new { e.IdentityProviderId, e.ExternalSubject }, "uq_external_identity").IsUnique();

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("created_at");
            entity.Property(e => e.Email)
                .HasMaxLength(320)
                .HasColumnName("email");
            entity.Property(e => e.ExternalSubject)
                .HasMaxLength(500)
                .HasColumnName("external_subject");
            entity.Property(e => e.IdentityProviderId).HasColumnName("identity_provider_id");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("updated_at");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.IdentityProvider).WithMany(p => p.UserExternalIdentities)
                .HasForeignKey(d => d.IdentityProviderId)
                .HasConstraintName("fk_external_identity_provider");

            entity.HasOne(d => d.User).WithMany(p => p.UserExternalIdentities)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("fk_external_identity_user");
        });

        modelBuilder.Entity<UserRole>(entity =>
        {
            entity.HasKey(e => new { e.UserId, e.RoleId }).HasName("pk_user_roles");

            entity.ToTable("user_roles");

            entity.HasIndex(e => e.RoleId, "idx_user_roles_role_id");

            entity.HasIndex(e => e.TenantId, "idx_user_roles_tenant_id");

            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.RoleId).HasColumnName("role_id");
            entity.Property(e => e.AssignedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("assigned_at");
            entity.Property(e => e.TenantId).HasColumnName("tenant_id");

            entity.HasOne(d => d.Role).WithMany(p => p.UserRoles)
                .HasForeignKey(d => d.RoleId)
                .HasConstraintName("fk_user_roles_role");

            entity.HasOne(d => d.Tenant).WithMany(p => p.UserRoles)
                .HasForeignKey(d => d.TenantId)
                .HasConstraintName("fk_user_roles_tenant");

            entity.HasOne(d => d.User).WithMany(p => p.UserRoles)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("fk_user_roles_user");
        });

        modelBuilder.Entity<UserSession>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("user_sessions_pkey");

            entity.ToTable("user_sessions");

            entity.HasIndex(e => e.ExpiresAt, "idx_user_sessions_expires_at");

            entity.HasIndex(e => e.UserId, "idx_user_sessions_user_id");

            entity.HasIndex(e => e.SessionTokenHash, "uq_user_sessions_token_hash").IsUnique();

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("created_at");
            entity.Property(e => e.ExpiresAt).HasColumnName("expires_at");
            entity.Property(e => e.LastSeenAt).HasColumnName("last_seen_at");
            entity.Property(e => e.LoginMethod)
                .HasMaxLength(20)
                .HasDefaultValueSql("'GOOGLE'::character varying")
                .HasColumnName("login_method");
            entity.Property(e => e.RevokedAt).HasColumnName("revoked_at");
            entity.Property(e => e.SessionTokenHash)
                .HasMaxLength(128)
                .HasColumnName("session_token_hash");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("updated_at");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.User).WithMany(p => p.UserSessions)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("fk_user_sessions_user");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
