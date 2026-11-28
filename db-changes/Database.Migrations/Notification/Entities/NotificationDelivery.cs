using System;
using System.Collections.Generic;

namespace AIWorkHub.Database.Migrations.NotificationStore.Entities;

public partial class NotificationDelivery
{
    public long Id { get; set; }

    public long TenantId { get; set; }

    public long NotificationId { get; set; }

    public string Channel { get; set; } = null!;

    public string Status { get; set; } = null!;

    public DateTime? DeliveredAt { get; set; }

    public string? ErrorMessage { get; set; }

    public int RetryCount { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Notification Notification { get; set; } = null!;
}
