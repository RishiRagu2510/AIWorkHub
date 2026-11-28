using System;
using System.Collections.Generic;

namespace AIWorkHub.Database.Migrations.Identity.Entities;

public partial class EmployeeSkill
{
    public long Id { get; set; }

    public long TenantId { get; set; }

    public long EmployeeId { get; set; }

    public string SkillName { get; set; } = null!;

    public string? Category { get; set; }

    public int Proficiency { get; set; }

    public decimal YearsOfExperience { get; set; }

    public DateOnly? LastUsedDate { get; set; }

    public long? SkillId { get; set; }

    public virtual Employee Employee { get; set; } = null!;

    public virtual Skill? Skill { get; set; }

    public virtual Tenant Tenant { get; set; } = null!;
}
