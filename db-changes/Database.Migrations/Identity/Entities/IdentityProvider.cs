using System;
using System.Collections.Generic;

namespace AIWorkHub.Database.Migrations.Identity.Entities;

public partial class IdentityProvider
{
    public long Id { get; set; }

    public long TenantId { get; set; }

    public string ProviderName { get; set; } = null!;

    public string ProviderType { get; set; } = null!;

    public string ClientId { get; set; } = null!;

    public string? Authority { get; set; }

    public bool Enabled { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual Tenant Tenant { get; set; } = null!;

    public virtual ICollection<UserExternalIdentity> UserExternalIdentities { get; set; } = new List<UserExternalIdentity>();
}
