using System;
using System.Collections.Generic;

namespace AIWorkHub.Database.Migrations.Audit.Entities;

public partial class AuditLog
{
    public long Id { get; set; }

    public long? TenantId { get; set; }

    public long? ActorUserId { get; set; }

    public string Action { get; set; } = null!;

    public string? EntityType { get; set; }

    public long? EntityId { get; set; }

    public string? Source { get; set; }

    public string? OldValues { get; set; }

    public string? NewValues { get; set; }

    public string Metadata { get; set; } = null!;

    public DateTime OccurredAt { get; set; }

    public Guid? EventId { get; set; }
}
