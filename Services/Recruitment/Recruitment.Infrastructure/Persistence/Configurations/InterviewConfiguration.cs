using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Recruitment.Domain.Entities;

namespace Recruitment.Infrastructure.Persistence.Configurations;

public sealed class InterviewConfiguration : IEntityTypeConfiguration<Interview>
{
    public void Configure(EntityTypeBuilder<Interview> builder)
    {
        builder.ToTable("interviews");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedOnAdd();

        builder.Property(x => x.ApplicationId).HasColumnName("application_id").IsRequired();
        builder.Property(x => x.RoundName).HasColumnName("round_name").HasMaxLength(100).IsRequired();
        builder.Property(x => x.ScheduledAt).HasColumnName("scheduled_at").IsRequired();
        builder.Property(x => x.InterviewerEmail).HasColumnName("interviewer_email").HasMaxLength(320).IsRequired();
        builder.Property(x => x.MeetingLink).HasColumnName("meeting_link").HasMaxLength(1000);
        builder.Property(x => x.Feedback).HasColumnName("feedback").HasMaxLength(4000);
        builder.Property(x => x.Rating).HasColumnName("rating");
        builder.Property(x => x.Passed).HasColumnName("passed");

        builder.Property(x => x.CreatedAt).HasColumnName("created_at").IsRequired();
        builder.Property(x => x.UpdatedAt).HasColumnName("updated_at").IsRequired();

        builder.HasIndex(x => x.ApplicationId).HasDatabaseName("ix_interviews_application");
    }
}
