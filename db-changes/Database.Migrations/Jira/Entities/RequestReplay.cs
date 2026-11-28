using System;
using System.Collections.Generic;

namespace AIWorkHub.Database.Migrations.Jira.Entities;

public partial class RequestReplay
{
    public long TenantId { get; set; }

    public long UserId { get; set; }

    public string Key { get; set; } = null!;

    public string Hash { get; set; } = null!;

    public int Status { get; set; }

    public string Response { get; set; } = null!;

    public string? Etag { get; set; }

    public string? Location { get; set; }

    public long IssueId { get; set; }

    public DateTime CreatedAt { get; set; }

    public string? ResourceType { get; set; }

    public long? ResourceId { get; set; }
}
