using System;
using System.Collections.Generic;

namespace AIWorkHub.Database.Migrations.Identity.Entities;

public partial class EmployeeOutbox
{
    public long Id { get; set; }

    public Guid EventId { get; set; }

    public string Payload { get; set; } = null!;

    public DateTime OccurredAt { get; set; }

    public DateTime? ProcessedAt { get; set; }

    public int AttemptCount { get; set; }

    public DateTime? NextAttemptAt { get; set; }

    public DateTime? LockedUntil { get; set; }

    public string? LockedBy { get; set; }
}
