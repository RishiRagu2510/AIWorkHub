using System;
using System.Collections.Generic;

namespace AIWorkHub.Database.Migrations.Identity.Entities;

public partial class EmployeeAbsencePolicy
{
    public long TenantId { get; set; }

    public int Year { get; set; }

    public int CasualDays { get; set; }

    public int SickDays { get; set; }

    public int EarnedDays { get; set; }

    public string Holidays { get; set; } = null!;

    public int Version { get; set; }

    public virtual Tenant Tenant { get; set; } = null!;
}
