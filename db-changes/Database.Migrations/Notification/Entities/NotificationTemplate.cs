using System;
using System.Collections.Generic;

namespace AIWorkHub.Database.Migrations.NotificationStore.Entities;

public partial class NotificationTemplate
{
    public long Id { get; set; }

    public long TenantId { get; set; }

    public string Code { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string Channel { get; set; } = null!;

    public string? SubjectTemplate { get; set; }

    public string BodyTemplate { get; set; } = null!;

    public bool Active { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }
}
