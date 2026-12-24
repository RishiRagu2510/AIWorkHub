using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Recruitment.Contracts;

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record CreateCandidateRequest(
    [Required, StringLength(100)] string FirstName,
    [Required, StringLength(100)] string LastName,
    [Required, EmailAddress, StringLength(320)] string Email,
    [StringLength(40)] string? Phone = null,
    [StringLength(2000)] string? ResumeUrl = null,
    [StringLength(200)] string? CurrentCompany = null,
    [StringLength(100)] string? CurrentDesignation = null,
    [Range(0, 50)] decimal TotalExperienceYears = 0,
    [StringLength(2000)] string? ExtractedSkills = null);

public sealed record CandidateResponse(
    long Id,
    string FirstName,
    string LastName,
    string Email,
    string? Phone,
    string? ResumeUrl,
    string? CurrentCompany,
    string? CurrentDesignation,
    decimal TotalExperienceYears,
    string? ExtractedSkills,
    DateTimeOffset CreatedAt);
