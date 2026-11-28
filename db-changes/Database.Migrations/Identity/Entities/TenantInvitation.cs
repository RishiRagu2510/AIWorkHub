using System;
using System.Collections.Generic;

namespace AIWorkHub.Database.Migrations.Identity.Entities;

public partial class TenantInvitation
{
    public Guid Id { get; set; }

    public long TenantId { get; set; }

    public string Email { get; set; } = null!;

    public string RoleCode { get; set; } = null!;

    public long InvitedByUserId { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime ExpiresAt { get; set; }

    public DateTime? AcceptedAt { get; set; }

    public DateTime? RevokedAt { get; set; }

    public virtual Tenant Tenant { get; set; } = null!;
}
