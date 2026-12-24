using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Recruitment.Domain.Entities;

namespace Recruitment.Infrastructure.Persistence.Configurations;

public sealed class DemandConfiguration : IEntityTypeConfiguration<Demand>
{
    public void Configure(EntityTypeBuilder<Demand> builder)
    {
        builder.ToTable("demands");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedOnAdd();

        builder.Property(x => x.Title).HasColumnName("title").HasMaxLength(200).IsRequired();
        builder.Property(x => x.Description).HasColumnName("description").HasMaxLength(4000).IsRequired();
        builder.Property(x => x.DepartmentId).HasColumnName("department_id");
        builder.Property(x => x.ProjectId).HasColumnName("project_id");
        builder.Property(x => x.Headcount).HasColumnName("headcount").IsRequired();
        builder.Property(x => x.ExperienceLevel).HasColumnName("experience_level").HasMaxLength(50).IsRequired();
        builder.Property(x => x.Location).HasColumnName("location").HasMaxLength(100).IsRequired();
        builder.Property(x => x.EmploymentType).HasColumnName("employment_type").HasConversion<string>().IsRequired();
        builder.Property(x => x.Priority).HasColumnName("priority").HasConversion<string>().IsRequired();
        builder.Property(x => x.StartDate).HasColumnName("start_date").HasMaxLength(32);
        builder.Property(x => x.TargetDate).HasColumnName("target_date").HasMaxLength(32);
        builder.Property(x => x.Status).HasColumnName("status").HasConversion<string>().IsRequired();
        builder.Property(x => x.HiringManagerId).HasColumnName("hiring_manager_id");
        builder.Property(x => x.ApprovedById).HasColumnName("approved_by_id");
        builder.Property(x => x.ApprovedAt).HasColumnName("approved_at");
        builder.Property(x => x.ApprovalNotes).HasColumnName("approval_notes").HasMaxLength(1000);
        builder.Property(x => x.ClosureReason).HasColumnName("closure_reason").HasMaxLength(500);
        builder.Property(x => x.InternalSearchStartedAt).HasColumnName("internal_search_started_at");

        builder.Property(x => x.CreatedAt).HasColumnName("created_at").IsRequired();
        builder.Property(x => x.UpdatedAt).HasColumnName("updated_at").IsRequired();

        builder.HasMany(x => x.Skills)
            .WithOne()
            .HasForeignKey(x => new { x.TenantId, x.DemandId }).HasPrincipalKey(x => new { x.TenantId, x.Id })
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => x.Status).HasDatabaseName("ix_demands_status");
        builder.HasIndex(x => x.ProjectId).HasDatabaseName("ix_demands_project");
    }
}
