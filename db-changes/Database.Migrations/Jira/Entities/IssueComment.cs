using System;
using System.Collections.Generic;

namespace AIWorkHub.Database.Migrations.Jira.Entities;

public partial class IssueComment
{
    public long Id { get; set; }

    public long TenantId { get; set; }

    public long IssueId { get; set; }

    public long AuthorUserId { get; set; }

    public string Body { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual Issue Issue { get; set; } = null!;
}
