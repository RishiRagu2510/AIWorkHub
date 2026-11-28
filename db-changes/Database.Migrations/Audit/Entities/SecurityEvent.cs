using System;
using System.Collections.Generic;
using System.Net;

namespace AIWorkHub.Database.Migrations.Audit.Entities;

public partial class SecurityEvent
{
    public long Id { get; set; }

    public long? TenantId { get; set; }

    public long? UserId { get; set; }

    public string EventType { get; set; } = null!;

    public string Severity { get; set; } = null!;

    public IPAddress? SourceIp { get; set; }

    public string? UserAgent { get; set; }

    public string Metadata { get; set; } = null!;

    public DateTime OccurredAt { get; set; }
}
