using System;
using System.Collections.Generic;

namespace AIWorkHub.Database.Migrations.Identity.Entities;

public partial class CareerLevelSkill
{
    public long Id { get; set; }

    public long CareerLevelId { get; set; }

    public long SkillId { get; set; }

    public int RequiredProficiency { get; set; }

    public int TargetProficiency { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual CareerLevel CareerLevel { get; set; } = null!;

    public virtual Skill Skill { get; set; } = null!;
}
