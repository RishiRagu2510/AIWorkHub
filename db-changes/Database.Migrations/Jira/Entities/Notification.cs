using System;
using System.Collections.Generic;

namespace AIWorkHub.Database.Migrations.Jira.Entities;

public partial class Notification
{
    public Guid Id { get; set; }

    public Guid EventId { get; set; }

    public long TenantId { get; set; }

    public long RecipientUserId { get; set; }

    public long ActorUserId { get; set; }

    public long IssueId { get; set; }

    public string Kind { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public DateTime? ReadAt { get; set; }

    public long? TimesheetPeriodId { get; set; }

    public string? Reason { get; set; }

    public virtual TimesheetPeriod? TimesheetPeriod { get; set; }
}
