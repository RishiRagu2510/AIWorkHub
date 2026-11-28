using System;
using System.Collections.Generic;

namespace AIWorkHub.Database.Migrations.Identity.Entities;

public partial class Employee
{
    public long Id { get; set; }

    public long TenantId { get; set; }

    public long UserId { get; set; }

    public string EmployeeCode { get; set; } = null!;

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string? PreferredName { get; set; }

    public string WorkEmail { get; set; } = null!;

    public string? Phone { get; set; }

    public string? ProfilePhotoUrl { get; set; }

    public long? DepartmentId { get; set; }

    public long? DisciplineId { get; set; }

    public long? JobTitleId { get; set; }

    public long? DesignationId { get; set; }

    public long? GradeId { get; set; }

    public long? LocationId { get; set; }

    public long? ManagerEmployeeId { get; set; }

    public string EmploymentType { get; set; } = null!;

    public string EmploymentStatus { get; set; } = null!;

    public DateOnly JoiningDate { get; set; }

    public DateOnly? EndDate { get; set; }

    public bool IsDeleted { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public long? CareerProfileId { get; set; }

    public long? CareerLevelId { get; set; }

    public string? WorkAddress { get; set; }

    public string? AadharNumber { get; set; }

    public string? PermanentAddress { get; set; }

    public string? EmergencyContactName { get; set; }

    public string? EmergencyContactPhone { get; set; }

    public string? EmergencyContactRelation { get; set; }

    public virtual CareerLevel? CareerLevel { get; set; }

    public virtual CareerProfile? CareerProfile { get; set; }

    public virtual ICollection<EmployeeAbsenceRequest> EmployeeAbsenceRequests { get; set; } = new List<EmployeeAbsenceRequest>();

    public virtual ICollection<EmployeeCareerHistory> EmployeeCareerHistories { get; set; } = new List<EmployeeCareerHistory>();

    public virtual ICollection<EmployeeCertification> EmployeeCertifications { get; set; } = new List<EmployeeCertification>();

    public virtual ICollection<EmployeeCompensation> EmployeeCompensations { get; set; } = new List<EmployeeCompensation>();

    public virtual ICollection<EmployeeEducation> EmployeeEducations { get; set; } = new List<EmployeeEducation>();

    public virtual ICollection<EmployeeExperience> EmployeeExperiences { get; set; } = new List<EmployeeExperience>();

    public virtual ICollection<EmployeeLanguage> EmployeeLanguages { get; set; } = new List<EmployeeLanguage>();

    public virtual Employee? EmployeeNavigation { get; set; }

    public virtual EmployeeOnboardingLink? EmployeeOnboardingLink { get; set; }

    public virtual EmployeeReference? EmployeeReference { get; set; }

    public virtual EmployeeReference? EmployeeReference1 { get; set; }

    public virtual EmployeeReference? EmployeeReference2 { get; set; }

    public virtual EmployeeReference? EmployeeReference3 { get; set; }

    public virtual EmployeeReference? EmployeeReference4 { get; set; }

    public virtual EmployeeReference? EmployeeReferenceNavigation { get; set; }

    public virtual ICollection<EmployeeSkill> EmployeeSkills { get; set; } = new List<EmployeeSkill>();

    public virtual ICollection<Employee> InverseEmployeeNavigation { get; set; } = new List<Employee>();

    public virtual Tenant Tenant { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
