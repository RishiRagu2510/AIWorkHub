using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Recruitment.Contracts;

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record DemandSkillRequest(
    [Required, StringLength(150)] string SkillName,
    bool IsRequired = true,
    [Range(0, 50)] int MinYearsExperience = 1,
    [Range(1, 5)] int Proficiency = 3);

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record CreateDemandRequest(
    [Required, StringLength(200)] string Title,
    [Required, StringLength(4000)] string Description,
    long? DepartmentId,
    long? ProjectId,
    [Range(1, 100)] int Headcount = 1,
    [StringLength(50)] string ExperienceLevel = "Mid",
    [StringLength(100)] string Location = "Remote",
    string EmploymentType = "FullTime",
    string Priority = "Medium",
    long? HiringManagerId = null,
    string? StartDate = null,
    string? TargetDate = null,
    List<DemandSkillRequest>? Skills = null,
    decimal? BudgetCeiling = null);

public sealed record DemandSkillResponse(
    long Id,
    string SkillName,
    bool IsRequired,
    int MinYearsExperience,
    int Proficiency);

public sealed record DemandResponse(
    long Id,
    string Title,
    string Description,
    long? DepartmentId,
    long? ProjectId,
    int Headcount,
    string ExperienceLevel,
    string Location,
    string EmploymentType,
    string Priority,
    string? StartDate,
    string? TargetDate,
    string Status,
    long? HiringManagerId,
    long? ApprovedById,
    DateTimeOffset? ApprovedAt,
    string? ApprovalNotes,
    DateTimeOffset? InternalSearchStartedAt,
    DateTimeOffset CreatedAt,
    IReadOnlyCollection<DemandSkillResponse> Skills,
    decimal? BudgetCeiling = null,
    int InternalFilledCount = 0,
    int ExternalFilledCount = 0,
    string ApprovalStage = "None",
    bool IsApprovalEscalated = false);

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record ApproveDemandRequest(
    [StringLength(1000)] string? Notes = null,
    [StringLength(50)] string? SearchType = null);

public sealed record DemandSearchRequest(
    string? Search = null,
    string? Status = null,
    long? DepartmentId = null,
    long? ProjectId = null,
    int Page = 1,
    int PageSize = 20);

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record RecordDemandFillRequest(
    [Required, StringLength(20)] string Track,
    [Range(1, 100)] int Count = 1);

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record SuggestSkillsRequest(
    [Required, StringLength(200)] string Title,
    [StringLength(50)] string ExperienceLevel = "Mid");

public sealed record SuggestSkillsResponse(
    IReadOnlyList<string> SuggestedSkills,
    bool FromCache);

public sealed record TimeToFillPredictionResponse(
    int EstimatedDays,
    int MinDays,
    int MaxDays,
    string Confidence,
    string Rationale);

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record RejectDemandRequest(
    [Required, StringLength(1000)] string Reason);

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record ResumeDemandRequest(
    [StringLength(50)] string? TargetStatus = null);

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record CloseDemandRequest(
    [Required, StringLength(500)] string Reason);
