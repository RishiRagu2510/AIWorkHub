using System;
using System.Collections.Generic;

namespace AIWorkHub.Database.Migrations.Jira.Entities;

public partial class IssueAttachment
{
    public long Id { get; set; }

    public long TenantId { get; set; }

    public long IssueId { get; set; }

    public string FileName { get; set; } = null!;

    public string ObjectKey { get; set; } = null!;

    public string? ContentType { get; set; }

    public long? FileSizeBytes { get; set; }

    public long UploadedByUserId { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Issue Issue { get; set; } = null!;
}
