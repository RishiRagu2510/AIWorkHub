using System;
using System.Collections.Generic;

namespace AIWorkHub.Database.Migrations.Identity.Entities;

public partial class SchemaDataCleanup
{
    public string Name { get; set; } = null!;

    public DateTime AppliedAt { get; set; }
}
