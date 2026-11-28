using System;
using System.Collections.Generic;

namespace AIWorkHub.Database.Migrations.Jira.Entities;

public partial class EmployeeOnboardingRequest
{
    public long IssueId { get; set; }

    public long TenantId { get; set; }

    public string Data { get; set; } = null!;

    public string Status { get; set; } = null!;

    public long? ReviewedBy { get; set; }

    public DateTime? ReviewedAt { get; set; }

    public string? ReviewNote { get; set; }

    public long? EmployeeId { get; set; }

    public int Revision { get; set; }

    public virtual Issue Issue { get; set; } = null!;
}
