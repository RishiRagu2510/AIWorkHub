using System;
using System.Collections.Generic;

namespace AIWorkHub.Database.Migrations.Jira.Entities;

public partial class IssueActivity
{
    public Guid EventId { get; set; }

    public long TenantId { get; set; }

    public string EntityType { get; set; } = null!;

    public long EntityId { get; set; }

    public long? ProjectId { get; set; }

    public long ActorUserId { get; set; }

    public string Action { get; set; } = null!;

    public string? OldValues { get; set; }

    public string? NewValues { get; set; }

    public DateTime OccurredAt { get; set; }
}
