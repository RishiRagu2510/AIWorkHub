using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Recruitment.Contracts;

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record CreateJobPostingRequest(
    long DemandId,
    [Required, StringLength(200)] string JobTitle,
    [Required, StringLength(4000)] string Description,
    [StringLength(100)] string Location = "Remote",
    string EmploymentType = "FullTime",
    [Required, StringLength(1000)] string RequiredSkills = "");

public sealed record JobPostingResponse(
    long Id,
    long DemandId,
    string JobTitle,
    string Description,
    string Location,
    string EmploymentType,
    string RequiredSkills,
    string Status,
    DateTimeOffset? PublishedAt,
    string? PublicUrl,
    DateTimeOffset CreatedAt,
    string? ExperienceLevel = null);
