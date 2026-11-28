using System;
using System.Collections.Generic;

namespace AIWorkHub.Database.Migrations.Identity.Entities;

public partial class CareerLevel
{
    public long Id { get; set; }

    public long CareerProfileId { get; set; }

    public long GradeId { get; set; }

    public string CareerTitle { get; set; } = null!;

    public int DisplayOrder { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual ICollection<CareerLevelSkill> CareerLevelSkills { get; set; } = new List<CareerLevelSkill>();

    public virtual CareerProfile CareerProfile { get; set; } = null!;

    public virtual ICollection<Employee> Employees { get; set; } = new List<Employee>();

    public virtual Grade Grade { get; set; } = null!;
}
