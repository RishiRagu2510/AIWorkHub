using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Recruitment.Domain.Entities;

namespace Recruitment.Infrastructure.Persistence.Configurations;

public sealed class BenchNominationConfiguration : IEntityTypeConfiguration<BenchNomination>
{
    public void Configure(EntityTypeBuilder<BenchNomination> builder)
    {
        builder.ToTable("bench_nominations");

        builder.HasKey(x => x.Id);
        builder.HasOne<Demand>().WithMany()
            .HasForeignKey(x => new { x.TenantId, x.DemandId })
            .HasPrincipalKey(x => new { x.TenantId, x.Id });
        builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedOnAdd();

        builder.Property(x => x.DemandId).HasColumnName("demand_id").IsRequired();
        builder.Property(x => x.EmployeeId).HasColumnName("employee_id").IsRequired();
        builder.Property(x => x.EmployeeName).HasColumnName("employee_name").HasMaxLength(100).IsRequired();
        builder.Property(x => x.EmployeeEmail).HasColumnName("employee_email").HasMaxLength(320).IsRequired();
        builder.Property(x => x.MatchScore).HasColumnName("match_score").HasPrecision(5, 2).IsRequired();
        builder.Property(x => x.MatchedSkills).HasColumnName("matched_skills").HasMaxLength(1000).IsRequired();
        builder.Property(x => x.Status).HasColumnName("status").HasConversion<string>().IsRequired();
        builder.Property(x => x.ReviewNotes).HasColumnName("review_notes").HasMaxLength(1000);
        builder.Property(x => x.ReviewedAt).HasColumnName("reviewed_at");

        builder.Property(x => x.CreatedAt).HasColumnName("created_at").IsRequired();
        builder.Property(x => x.UpdatedAt).HasColumnName("updated_at").IsRequired();

        builder.HasIndex(x => x.DemandId).HasDatabaseName("ix_bench_nominations_demand");
        builder.HasIndex(x => x.EmployeeId).HasDatabaseName("ix_bench_nominations_employee");
    }
}
