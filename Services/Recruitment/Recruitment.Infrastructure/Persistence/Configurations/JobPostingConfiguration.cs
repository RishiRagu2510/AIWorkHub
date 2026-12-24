using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Recruitment.Domain.Entities;

namespace Recruitment.Infrastructure.Persistence.Configurations;

public sealed class JobPostingConfiguration : IEntityTypeConfiguration<JobPosting>
{
    public void Configure(EntityTypeBuilder<JobPosting> builder)
    {
        builder.ToTable("job_postings");

        builder.HasKey(x => x.Id);
        builder.HasOne<Demand>().WithMany()
            .HasForeignKey(x => new { x.TenantId, x.DemandId })
            .HasPrincipalKey(x => new { x.TenantId, x.Id });
        builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedOnAdd();

        builder.Property(x => x.DemandId).HasColumnName("demand_id").IsRequired();
        builder.Property(x => x.JobTitle).HasColumnName("job_title").HasMaxLength(200).IsRequired();
        builder.Property(x => x.Description).HasColumnName("description").HasMaxLength(4000).IsRequired();
        builder.Property(x => x.Location).HasColumnName("location").HasMaxLength(100).IsRequired();
        builder.Property(x => x.EmploymentType).HasColumnName("employment_type").HasMaxLength(50).IsRequired();
        builder.Property(x => x.RequiredSkills).HasColumnName("required_skills").HasMaxLength(1000).IsRequired();
        builder.Property(x => x.Status).HasColumnName("status").HasConversion<string>().IsRequired();
        builder.Property(x => x.PublishedAt).HasColumnName("published_at");
        builder.Property(x => x.PublicUrl).HasColumnName("public_url").HasMaxLength(500);

        builder.Property(x => x.CreatedAt).HasColumnName("created_at").IsRequired();
        builder.Property(x => x.UpdatedAt).HasColumnName("updated_at").IsRequired();

        builder.HasIndex(x => x.DemandId).HasDatabaseName("ix_job_postings_demand");
        builder.HasIndex(x => x.Status).HasDatabaseName("ix_job_postings_status");
    }
}
