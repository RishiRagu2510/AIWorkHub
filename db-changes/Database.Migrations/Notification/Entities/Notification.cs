using System;
using System.Collections.Generic;

namespace AIWorkHub.Database.Migrations.NotificationStore.Entities;

public partial class Notification
{
    public long Id { get; set; }

    public long TenantId { get; set; }

    public long UserId { get; set; }

    public string NotificationType { get; set; } = null!;

    public string Title { get; set; } = null!;

    public string Message { get; set; } = null!;

    public string? EntityType { get; set; }

    public long? EntityId { get; set; }

    public string Channel { get; set; } = null!;

    public DateTime? ReadAt { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual ICollection<NotificationDelivery> NotificationDeliveries { get; set; } = new List<NotificationDelivery>();
}
