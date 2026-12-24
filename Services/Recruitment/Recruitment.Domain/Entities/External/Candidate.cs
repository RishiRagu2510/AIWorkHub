using Recruitment.Domain.Common;

namespace Recruitment.Domain.Entities;

public class Candidate : Entity
{
    public string FirstName { get; private set; } = string.Empty;
    public string LastName { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string? Phone { get; private set; }
    public string? ResumeUrl { get; private set; }
    public string? CurrentCompany { get; private set; }
    public string? CurrentDesignation { get; private set; }
    public decimal TotalExperienceYears { get; private set; }
    public string? ExtractedSkills { get; private set; } // Comma-separated or JSON string from AI

    private readonly List<Application> _applications = new();
    public IReadOnlyCollection<Application> Applications => _applications.AsReadOnly();

    protected Candidate() { }

    public Candidate(
        string firstName,
        string lastName,
        string email,
        string? phone,
        string? resumeUrl,
        string? currentCompany,
        string? currentDesignation,
        decimal totalExperienceYears,
        string? extractedSkills = null)
    {
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        Phone = phone;
        ResumeUrl = resumeUrl;
        CurrentCompany = currentCompany;
        CurrentDesignation = currentDesignation;
        TotalExperienceYears = totalExperienceYears;
        ExtractedSkills = extractedSkills;
    }

    public void UpdateProfile(string? phone, string? currentCompany, string? currentDesignation, decimal totalExperienceYears)
    {
        Phone = phone;
        CurrentCompany = currentCompany;
        CurrentDesignation = currentDesignation;
        TotalExperienceYears = totalExperienceYears;
        Touch();
    }

    public void SetResume(string resumeUrl, string? extractedSkills)
    {
        ResumeUrl = resumeUrl;
        ExtractedSkills = extractedSkills;
        Touch();
    }

    public void AddApplication(Application application)
    {
        _applications.Add(application);
        Touch();
    }
}
