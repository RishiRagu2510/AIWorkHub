using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Recruitment.Domain.Messaging;

namespace Recruitment.Infrastructure.Persistence.Configurations;

public sealed class HiringOutboxConfiguration : IEntityTypeConfiguration<HiringOutboxMessage>
{
    public void Configure(EntityTypeBuilder<HiringOutboxMessage> builder)
    {
        builder.ToTable("hiring_outbox");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedOnAdd();
        builder.Property(x => x.EventId).HasColumnName("event_id");
        builder.Property(x => x.OfferId).HasColumnName("offer_id");
        builder.Property(x => x.Payload).HasColumnName("payload").IsRequired();
        builder.Property(x => x.CreatedAt).HasColumnName("created_at");
        builder.Property(x => x.UpdatedAt).HasColumnName("updated_at");
        builder.Property(x => x.PublishedAt).HasColumnName("published_at");
        builder.Property(x => x.Attempts).HasColumnName("attempts");
        builder.Property(x => x.NextAttemptAt).HasColumnName("next_attempt_at");
        builder.Property(x => x.LeaseId).HasColumnName("lease_id");
        builder.Property(x => x.LeaseUntil).HasColumnName("lease_until");
        builder.Property(x => x.LastError).HasColumnName("last_error");
        builder.HasIndex(x => x.EventId).IsUnique();
        builder.HasIndex(x => new { x.TenantId, x.OfferId }).IsUnique();
    }
}
