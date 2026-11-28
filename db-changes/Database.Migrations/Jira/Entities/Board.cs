using System;
using System.Collections.Generic;

namespace AIWorkHub.Database.Migrations.Jira.Entities;

public partial class Board
{
    public long Id { get; set; }

    public long TenantId { get; set; }

    public long ProjectId { get; set; }

    public string Name { get; set; } = null!;

    public string BoardType { get; set; } = null!;

    public string FilterDefinition { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual ICollection<BoardColumn> BoardColumns { get; set; } = new List<BoardColumn>();

    public virtual Project Project { get; set; } = null!;

    public virtual ICollection<Sprint> Sprints { get; set; } = new List<Sprint>();
}
