using System;
using System.Collections.Generic;

namespace AIWorkHub.Database.Migrations.Jira.Entities;

public partial class IssueHistory
{
    public long Id { get; set; }

    public long TenantId { get; set; }

    public long IssueId { get; set; }

    public long? ChangedByUserId { get; set; }

    public string FieldName { get; set; } = null!;

    public string? OldValue { get; set; }

    public string? NewValue { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Issue Issue { get; set; } = null!;
}
