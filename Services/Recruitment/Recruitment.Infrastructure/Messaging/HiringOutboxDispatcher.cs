using System.Text.Json;
using Kafka;
using Microsoft.EntityFrameworkCore;
using Recruitment.Infrastructure.Persistence;

namespace Recruitment.Infrastructure.Messaging;

// At-least-once delivery: a crash after Kafka acknowledges but before marking published replays the same EventId.
public sealed class HiringOutboxDispatcher(RecruitmentDbContext db, IKafkaProducer producer)
{
    public const string Topic = "talentgrid.candidate.hired";

    public async Task<int> DispatchAsync(CancellationToken ct = default)
    {
        // The shared producer deliberately no-ops when Kafka is disabled. Never acknowledge those messages.
        if (producer is NoOpKafkaProducer) return 0;
        var now = DateTimeOffset.UtcNow;
        // Only this background dispatcher bypasses tenant filters; payloads are immutable and tenant-qualified.
        var pending = await db.HiringOutbox.IgnoreQueryFilters().AsNoTracking()
            .Where(m => m.PublishedAt == null && (m.NextAttemptAt == null || m.NextAttemptAt <= now)
                && (m.LeaseUntil == null || m.LeaseUntil <= now))
            .OrderBy(m => m.Id).Take(25).ToListAsync(ct);
        var published = 0;
        foreach (var message in pending)
        {
            var lease = Guid.NewGuid();
            var claimed = await db.Database.ExecuteSqlInterpolatedAsync($"""
                UPDATE hiring_outbox SET lease_id = {lease}, lease_until = NOW() + INTERVAL '2 minutes'
                WHERE id = {message.Id} AND published_at IS NULL
                    AND (next_attempt_at IS NULL OR next_attempt_at <= NOW())
                    AND (lease_until IS NULL OR lease_until <= NOW())
                """, ct);
            if (claimed != 1) continue;
            try
            {
                // JsonElement preserves the event object instead of serializing the stored JSON as a string.
                var payload = JsonSerializer.Deserialize<JsonElement>(message.Payload);
                await producer.PublishAsync(Topic, payload, ct);
                published += await db.Database.ExecuteSqlInterpolatedAsync($"""
                    UPDATE hiring_outbox SET published_at = NOW(), updated_at = NOW(),
                        attempts = attempts + 1, last_error = NULL, next_attempt_at = NULL, lease_id = NULL, lease_until = NULL
                    WHERE id = {message.Id} AND lease_id = {lease} AND published_at IS NULL
                    """, ct);
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested) { throw; }
            catch (Exception ex)
            {
                var retryAt = DateTimeOffset.UtcNow.AddSeconds(Math.Min(300, Math.Pow(2, Math.Min(message.Attempts + 1, 9))));
                // Store only the exception type: broker errors can contain payloads/PII.
                var error = ex.GetType().Name;
                await db.Database.ExecuteSqlInterpolatedAsync($"""
                    UPDATE hiring_outbox SET attempts = attempts + 1, next_attempt_at = {retryAt}, last_error = {error},
                        updated_at = NOW(), lease_id = NULL, lease_until = NULL
                    WHERE id = {message.Id} AND lease_id = {lease} AND published_at IS NULL
                    """, ct);
            }
        }
        return published;
    }
}
