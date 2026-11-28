using System;
using System.Collections.Generic;

namespace AIWorkHub.Database.Migrations.Jira.Entities;

public partial class BoardColumn
{
    public long Id { get; set; }

    public long BoardId { get; set; }

    public string Name { get; set; } = null!;

    public string StatusCode { get; set; } = null!;

    public int Position { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Board Board { get; set; } = null!;
}
