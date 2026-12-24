using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Recruitment.Contracts;

public sealed record BenchSearchRequest(
    long DemandId,
    [Range(0, 100)] decimal MinMatchScore = 50,
    [Range(1, 50)] int MaxResults = 10);

public sealed record BenchCandidateMatchDto(
    long EmployeeId,
    string EmployeeName,
    string WorkEmail,
    decimal MatchScore,
    IReadOnlyList<string> MatchedSkills,
    IReadOnlyList<string> MissingSkills,
    decimal ExperienceYears,
    string CurrentStatus);

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record NominateBenchRequest(
    long DemandId,
    long EmployeeId,
    [Required, StringLength(100)] string EmployeeName,
    [Required, EmailAddress, StringLength(320)] string EmployeeEmail,
    [Range(0, 100)] decimal MatchScore,
    [Required, StringLength(1000)] string MatchedSkills);

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record ReviewNominationRequest(
    bool Accept,
    [StringLength(1000)] string? Notes = null);

public sealed record NominationResponse(
    long Id,
    long DemandId,
    long EmployeeId,
    string EmployeeName,
    string EmployeeEmail,
    decimal MatchScore,
    string MatchedSkills,
    string Status,
    string? ReviewNotes,
    DateTimeOffset? ReviewedAt,
    DateTimeOffset CreatedAt);

public sealed record WorkforceProjectAllocationDto(
    long ProjectId,
    string ProjectKey,
    string ProjectName,
    int Percentage,
    DateOnly? StartDate,
    DateOnly? EndDate);

public sealed record WorkforceSkillDto(
    string SkillName,
    int Proficiency,
    decimal YearsOfExperience);

public sealed record WorkforceEngineerDto(
    long EmployeeId,
    long UserId,
    string EmployeeCode,
    string Name,
    string Email,
    string Department,
    string Designation,
    string Location,
    string EmploymentType,
    decimal ExperienceYears,
    int AllocationPercentage,
    string AvailabilityStatus,
    IReadOnlyList<WorkforceSkillDto> Skills,
    IReadOnlyList<WorkforceProjectAllocationDto> AllocatedProjects);

public sealed record WorkforceOverviewResponse(
    int TotalEngineers,
    int AvailableCount,
    int PartiallyAllocatedCount,
    int AllocatedCount,
    decimal BenchPercentage,
    IReadOnlyList<WorkforceEngineerDto> Engineers);

public sealed record SkillGapItemDto(
    string SkillName,
    int DemandCount,
    int BenchCount,
    int TotalSupplyCount,
    int GapCount,
    decimal GapScore,
    string GapLevel,
    string TrendDirection);

public sealed record SkillsHeatmapResponse(
    int TotalSkills,
    int CriticalSkills,
    int HighSkills,
    int MediumSkills,
    int LowSkills,
    DateTimeOffset GeneratedAt,
    IReadOnlyList<SkillGapItemDto> Skills);
