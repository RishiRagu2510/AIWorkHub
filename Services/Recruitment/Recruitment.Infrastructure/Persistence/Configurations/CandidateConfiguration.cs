using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Recruitment.Domain.Entities;

namespace Recruitment.Infrastructure.Persistence.Configurations;

public sealed class CandidateConfiguration : IEntityTypeConfiguration<Candidate>
{
    public void Configure(EntityTypeBuilder<Candidate> builder)
    {
        builder.ToTable("candidates");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedOnAdd();

        builder.Property(x => x.FirstName).HasColumnName("first_name").HasMaxLength(100).IsRequired();
        builder.Property(x => x.LastName).HasColumnName("last_name").HasMaxLength(100).IsRequired();
        builder.Property(x => x.Email).HasColumnName("email").HasMaxLength(320).IsRequired();
        builder.Property(x => x.Phone).HasColumnName("phone").HasMaxLength(40);
        builder.Property(x => x.ResumeUrl).HasColumnName("resume_url").HasMaxLength(2000);
        builder.Property(x => x.CurrentCompany).HasColumnName("current_company").HasMaxLength(200);
        builder.Property(x => x.CurrentDesignation).HasColumnName("current_designation").HasMaxLength(100);
        builder.Property(x => x.TotalExperienceYears).HasColumnName("total_experience_years").HasPrecision(4, 1).IsRequired();
        builder.Property(x => x.ExtractedSkills).HasColumnName("extracted_skills").HasMaxLength(2000);

        builder.Property(x => x.CreatedAt).HasColumnName("created_at").IsRequired();
        builder.Property(x => x.UpdatedAt).HasColumnName("updated_at").IsRequired();

        builder.HasMany(x => x.Applications)
            .WithOne()
            .HasForeignKey(x => new { x.TenantId, x.CandidateId }).HasPrincipalKey(x => new { x.TenantId, x.Id })
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => new { x.TenantId, x.Email }).IsUnique().HasDatabaseName("ix_candidates_email");
    }
}
