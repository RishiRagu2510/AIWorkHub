using System;
using System.Collections.Generic;

namespace AIWorkHub.Database.Migrations.Identity.Entities;

public partial class Tenant
{
    public string? EmailDomain { get; set; }

    public long Id { get; set; }

    public string Name { get; set; } = null!;

    public string Slug { get; set; } = null!;

    public string Status { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual ICollection<EmailVerification> EmailVerifications { get; set; } = new List<EmailVerification>();

    public virtual ICollection<EmployeeAbsencePolicy> EmployeeAbsencePolicies { get; set; } = new List<EmployeeAbsencePolicy>();

    public virtual ICollection<EmployeeAbsenceRequest> EmployeeAbsenceRequests { get; set; } = new List<EmployeeAbsenceRequest>();

    public virtual ICollection<EmployeeCareerHistory> EmployeeCareerHistories { get; set; } = new List<EmployeeCareerHistory>();

    public virtual ICollection<EmployeeCertification> EmployeeCertifications { get; set; } = new List<EmployeeCertification>();

    public virtual ICollection<EmployeeCompensation> EmployeeCompensations { get; set; } = new List<EmployeeCompensation>();

    public virtual ICollection<EmployeeEducation> EmployeeEducations { get; set; } = new List<EmployeeEducation>();

    public virtual ICollection<EmployeeExperience> EmployeeExperiences { get; set; } = new List<EmployeeExperience>();

    public virtual ICollection<EmployeeLanguage> EmployeeLanguages { get; set; } = new List<EmployeeLanguage>();

    public virtual ICollection<EmployeeOnboardingLink> EmployeeOnboardingLinks { get; set; } = new List<EmployeeOnboardingLink>();

    public virtual ICollection<EmployeeReference> EmployeeReferences { get; set; } = new List<EmployeeReference>();

    public virtual ICollection<EmployeeSkill> EmployeeSkills { get; set; } = new List<EmployeeSkill>();

    public virtual ICollection<Employee> Employees { get; set; } = new List<Employee>();

    public virtual ICollection<IdentityProvider> IdentityProviders { get; set; } = new List<IdentityProvider>();

    public virtual ICollection<Role> Roles { get; set; } = new List<Role>();

    public virtual ICollection<Team> Teams { get; set; } = new List<Team>();

    public virtual ICollection<TenantInvitation> TenantInvitations { get; set; } = new List<TenantInvitation>();

    public virtual TenantSetting? TenantSetting { get; set; }

    public virtual ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();

    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
