using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Recruitment.Domain.Entities;

namespace Recruitment.Infrastructure.Persistence.Configurations;

public sealed class ApplicationConfiguration : IEntityTypeConfiguration<Recruitment.Domain.Entities.Application>
{
    public void Configure(EntityTypeBuilder<Recruitment.Domain.Entities.Application> builder)
    {
        builder.ToTable("applications");

        builder.HasKey(x => x.Id);
        builder.HasOne<Demand>().WithMany()
            .HasForeignKey(x => new { x.TenantId, x.DemandId })
            .HasPrincipalKey(x => new { x.TenantId, x.Id });
        builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedOnAdd();

        builder.Property(x => x.CandidateId).HasColumnName("candidate_id").IsRequired();
        builder.Property(x => x.DemandId).HasColumnName("demand_id").IsRequired();
        builder.Property(x => x.Stage).HasColumnName("stage").HasConversion<string>().IsRequired();
        builder.Property(x => x.RejectionReason).HasColumnName("rejection_reason").HasMaxLength(1000);
        builder.Property(x => x.Notes).HasColumnName("notes").HasMaxLength(2000);

        builder.Property(x => x.CreatedAt).HasColumnName("created_at").IsRequired();
        builder.Property(x => x.UpdatedAt).HasColumnName("updated_at").IsRequired();

        builder.HasMany(x => x.Interviews)
            .WithOne()
            .HasForeignKey(x => new { x.TenantId, x.ApplicationId }).HasPrincipalKey(x => new { x.TenantId, x.Id })
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Offer)
            .WithOne()
            .HasForeignKey<Offer>(x => new { x.TenantId, x.ApplicationId }).HasPrincipalKey<Recruitment.Domain.Entities.Application>(x => new { x.TenantId, x.Id })
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => new { x.CandidateId, x.DemandId }).HasDatabaseName("ix_applications_candidate_demand");
        builder.HasIndex(x => x.Stage).HasDatabaseName("ix_applications_stage");
    }
}
