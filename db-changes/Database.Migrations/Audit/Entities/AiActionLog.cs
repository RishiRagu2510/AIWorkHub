using System;
using System.Collections.Generic;

namespace AIWorkHub.Database.Migrations.Audit.Entities;

public partial class AiActionLog
{
    public long Id { get; set; }

    public long? TenantId { get; set; }

    public long? UserId { get; set; }

    public string? AgentRunId { get; set; }

    public string ActionType { get; set; } = null!;

    public string? ToolName { get; set; }

    public string? TargetType { get; set; }

    public long? TargetId { get; set; }

    public string ActionStatus { get; set; } = null!;

    public long? ApprovalRequestId { get; set; }

    public string? InputMetadata { get; set; }

    public string? OutputMetadata { get; set; }

    public DateTime OccurredAt { get; set; }
}
