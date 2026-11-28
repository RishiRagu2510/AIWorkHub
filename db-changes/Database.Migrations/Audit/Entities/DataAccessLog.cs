using System;
using System.Collections.Generic;

namespace AIWorkHub.Database.Migrations.Audit.Entities;

public partial class DataAccessLog
{
    public long Id { get; set; }

    public long? TenantId { get; set; }

    public long? UserId { get; set; }

    public string ServiceName { get; set; } = null!;

    public string Operation { get; set; } = null!;

    public string ResourceType { get; set; } = null!;

    public long? ResourceId { get; set; }

    public string AccessResult { get; set; } = null!;

    public string Metadata { get; set; } = null!;

    public DateTime OccurredAt { get; set; }
}
