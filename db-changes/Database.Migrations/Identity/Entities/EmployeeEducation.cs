using System;
using System.Collections.Generic;

namespace AIWorkHub.Database.Migrations.Identity.Entities;

public partial class EmployeeEducation
{
    public long Id { get; set; }

    public long TenantId { get; set; }

    public long EmployeeId { get; set; }

    public string Institution { get; set; } = null!;

    public string Qualification { get; set; } = null!;

    public DateOnly StartDate { get; set; }

    public DateOnly? EndDate { get; set; }

    public string? FieldOfStudy { get; set; }

    public virtual Employee Employee { get; set; } = null!;

    public virtual Tenant Tenant { get; set; } = null!;
}
