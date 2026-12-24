using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Recruitment.Contracts;

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record CreateApplicationRequest(
    long CandidateId,
    long DemandId,
    [StringLength(2000)] string? Notes = null,
    [Range(0, 100)] decimal? AtsScore = null);

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record AdvanceStageRequest(
    [Required] string NextStage,
    [StringLength(2000)] string? Notes = null);

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record RejectApplicationRequest(
    [Required, StringLength(1000)] string Reason);

public sealed record ApplicationResponse(
    long Id,
    long CandidateId,
    long DemandId,
    string Stage,
    string? Notes,
    string? RejectionReason,
    DateTimeOffset CreatedAt,
    string? CandidateName = null,
    string? CandidateEmail = null);
