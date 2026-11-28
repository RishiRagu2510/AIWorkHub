using System;
using System.Collections.Generic;

namespace AIWorkHub.Database.Migrations.NotificationStore.Entities;

public partial class NotificationPreference
{
    public long Id { get; set; }

    public long TenantId { get; set; }

    public long UserId { get; set; }

    public string NotificationType { get; set; } = null!;

    public string Channel { get; set; } = null!;

    public bool Enabled { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }
}
