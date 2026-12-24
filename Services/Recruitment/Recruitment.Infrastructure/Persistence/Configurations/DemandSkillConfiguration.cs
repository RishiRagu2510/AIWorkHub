using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Recruitment.Domain.Entities;

namespace Recruitment.Infrastructure.Persistence.Configurations;

public sealed class DemandSkillConfiguration : IEntityTypeConfiguration<DemandSkill>
{
    public void Configure(EntityTypeBuilder<DemandSkill> builder)
    {
        builder.ToTable("demand_skills");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedOnAdd();

        builder.Property(x => x.DemandId).HasColumnName("demand_id").IsRequired();
        builder.Property(x => x.SkillName).HasColumnName("skill_name").HasMaxLength(150).IsRequired();
        builder.Property(x => x.IsRequired).HasColumnName("is_required").IsRequired();
        builder.Property(x => x.MinYearsExperience).HasColumnName("min_years_experience").IsRequired();
        builder.Property(x => x.Proficiency).HasColumnName("proficiency").IsRequired();

        builder.Property(x => x.CreatedAt).HasColumnName("created_at").IsRequired();
        builder.Property(x => x.UpdatedAt).HasColumnName("updated_at").IsRequired();

        builder.HasIndex(x => new { x.DemandId, x.SkillName }).HasDatabaseName("ix_demand_skills_demand_skill");
    }
}
