using System;
using System.Collections.Generic;

namespace AIWorkHub.Database.Migrations.Jira.Entities;

public partial class WorkLog
{
    public long Id { get; set; }

    public long TenantId { get; set; }

    public long UserId { get; set; }

    public long IssueId { get; set; }

    public long ProjectId { get; set; }

    public long PeriodId { get; set; }

    public DateOnly WorkDate { get; set; }

    public int DurationMinutes { get; set; }

    public string? Description { get; set; }

    public bool Billable { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public TimeOnly? StartTime { get; set; }

    public TimeOnly? EndTime { get; set; }

    public virtual Issue Issue { get; set; } = null!;

    public virtual Project Project { get; set; } = null!;

    public virtual TimesheetPeriod TimesheetPeriod { get; set; } = null!;
}
