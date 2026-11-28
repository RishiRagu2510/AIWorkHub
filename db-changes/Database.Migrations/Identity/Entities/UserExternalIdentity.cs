using System;
using System.Collections.Generic;

namespace AIWorkHub.Database.Migrations.Identity.Entities;

public partial class UserExternalIdentity
{
    public long Id { get; set; }

    public long UserId { get; set; }

    public long IdentityProviderId { get; set; }

    public string ExternalSubject { get; set; } = null!;

    public string? Email { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual IdentityProvider IdentityProvider { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
