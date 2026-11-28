using System;
using System.Collections.Generic;

namespace AIWorkHub.Database.Migrations.Identity.Entities;

public partial class EmployeeCertification
{
    public long Id { get; set; }

    public long TenantId { get; set; }

    public long EmployeeId { get; set; }

    public string Name { get; set; } = null!;

    public string Issuer { get; set; } = null!;

    public DateOnly IssuedDate { get; set; }

    public DateOnly? ExpiryDate { get; set; }

    public string? CredentialUrl { get; set; }

    public string? CredentialId { get; set; }

    public virtual Employee Employee { get; set; } = null!;

    public virtual Tenant Tenant { get; set; } = null!;
}
