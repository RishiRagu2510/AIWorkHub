using System;
using System.Collections.Generic;

namespace AIWorkHub.Database.Migrations.Jira.Entities;

public partial class IssueFileObject
{
    public Guid Id { get; set; }

    public long TenantId { get; set; }

    public long IssueId { get; set; }

    public long AuthorUserId { get; set; }

    public string Name { get; set; } = null!;

    public long Size { get; set; }

    public DateTime CreatedAt { get; set; }
}
