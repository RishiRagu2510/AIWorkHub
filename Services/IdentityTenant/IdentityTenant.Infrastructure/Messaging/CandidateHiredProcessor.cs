using IdentityTenant.Domain.Entities;
using IdentityTenant.Infrastructure.Persistence;
using Messaging.Events;
using Microsoft.EntityFrameworkCore;

namespace IdentityTenant.Infrastructure.Messaging;

public sealed class CandidateHiredProcessor(IdentityTenantDbContext db)
{
    public async Task ProcessAsync(CandidateHiredEvent message, CancellationToken ct = default)
    {
        if (message.EventId == Guid.Empty || message.TenantId <= 0 || message.CandidateId <= 0 || message.OfferId <= 0 ||
            message.EventType != "CANDIDATE_HIRED")
            throw new InvalidOperationException("Hiring event requires an event ID, tenant, candidate and offer.");
        var user = new User(message.TenantId, message.WorkEmail, $"{message.FirstName} {message.LastName}".Trim());
        await using var transaction = await db.Database.BeginTransactionAsync(ct);
        // ON CONFLICT serializes concurrent deliveries. A failed transaction rolls back this receipt too.
        var inserted = await db.Database.ExecuteSqlInterpolatedAsync($"""
            INSERT INTO candidate_hired_inbox (tenant_id, event_id, candidate_id, offer_id)
            VALUES ({message.TenantId}, {message.EventId}, {message.CandidateId}, {message.OfferId})
            ON CONFLICT (tenant_id, event_id) DO NOTHING
            """, ct);
        if (inserted == 1)
        {
            // The unique tenant/email key also handles different events referring to the same person.
            // Never overwrite existing accounts or mark email verified merely because an offer was accepted.
            await db.Database.ExecuteSqlInterpolatedAsync($"""
                INSERT INTO users (tenant_id, email, display_name, status, email_verified, created_at, updated_at)
                VALUES ({user.TenantId}, {user.Email}, {user.DisplayName}, 'ACTIVE', FALSE, {user.CreatedAt}, {user.UpdatedAt})
                ON CONFLICT (tenant_id, email) DO NOTHING
                """, ct);
        }
        await transaction.CommitAsync(ct);
    }
}
