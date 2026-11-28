using System;
using System.Collections.Generic;

namespace AIWorkHub.Database.Migrations.Identity.Entities;

public partial class User
{
    public long Id { get; set; }

    public long TenantId { get; set; }

    public string Email { get; set; } = null!;

    public string DisplayName { get; set; } = null!;

    public string Status { get; set; } = null!;

    public bool EmailVerified { get; set; }

    public DateTime? LastLoginAt { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual Employee? Employee { get; set; }

    public virtual ICollection<EmployeeAbsenceRequest> EmployeeAbsenceRequests { get; set; } = new List<EmployeeAbsenceRequest>();

    public virtual ICollection<EmployeeCareerHistory> EmployeeCareerHistories { get; set; } = new List<EmployeeCareerHistory>();

    public virtual LocalCredential? LocalCredential { get; set; }

    public virtual ICollection<TeamMember> TeamMembers { get; set; } = new List<TeamMember>();

    public virtual Tenant Tenant { get; set; } = null!;

    public virtual ICollection<UserExternalIdentity> UserExternalIdentities { get; set; } = new List<UserExternalIdentity>();

    public virtual ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();

    public virtual ICollection<UserSession> UserSessions { get; set; } = new List<UserSession>();
}
