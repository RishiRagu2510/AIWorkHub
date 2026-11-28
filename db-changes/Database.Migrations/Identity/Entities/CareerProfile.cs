using System;
using System.Collections.Generic;

namespace AIWorkHub.Database.Migrations.Identity.Entities;

public partial class CareerProfile
{
    public long Id { get; set; }

    public string Code { get; set; } = null!;

    public string Name { get; set; } = null!;

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual ICollection<CareerLevel> CareerLevels { get; set; } = new List<CareerLevel>();

    public virtual ICollection<Employee> Employees { get; set; } = new List<Employee>();
}
