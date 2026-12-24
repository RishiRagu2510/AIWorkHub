using Recruitment.Domain.Common;
using Recruitment.Domain.Enums;

namespace Recruitment.Domain.Entities;

public class JobPosting : Entity
{
    public long DemandId { get; private set; }
    public string JobTitle { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public string Location { get; private set; } = "Remote";
    public string EmploymentType { get; private set; } = "FullTime";
    public string RequiredSkills { get; private set; } = string.Empty;
    public JobPostingStatus Status { get; private set; } = JobPostingStatus.Draft;
    public DateTimeOffset? PublishedAt { get; private set; }
    public string? PublicUrl { get; private set; }

    protected JobPosting() { }

    public JobPosting(
        long demandId,
        string jobTitle,
        string description,
        string location,
        string employmentType,
        string requiredSkills)
    {
        DemandId = demandId;
        JobTitle = jobTitle;
        Description = description;
        Location = location;
        EmploymentType = employmentType;
        RequiredSkills = requiredSkills;
        Status = JobPostingStatus.Draft;
    }

    public void Publish(string? publicUrl = null)
    {
        Status = JobPostingStatus.Published;
        PublishedAt = DateTimeOffset.UtcNow;
        PublicUrl = publicUrl ?? $"/careers/jobs/{Id}";
        Touch();
    }

    public void Close()
    {
        Status = JobPostingStatus.Closed;
        Touch();
    }
}
