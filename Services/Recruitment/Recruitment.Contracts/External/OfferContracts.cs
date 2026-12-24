using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Recruitment.Contracts;

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record CreateOfferRequest(
    long ApplicationId,
    [Range(0, 100000000)] decimal Compensation,
    [Required, StringLength(3, MinimumLength = 3)] string Currency,
    [Required, StringLength(100)] string Designation,
    DateOnly JoiningDate,
    DateTimeOffset? ExpiryDate = null);

public sealed record OfferResponse(
    long Id,
    long ApplicationId,
    decimal Compensation,
    string Currency,
    string Designation,
    DateOnly JoiningDate,
    DateTimeOffset? ExpiryDate,
    string Status,
    string? DocuSignEnvelopeId,
    string? RejectionReason = null);

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record SendOfferRequest(
    [StringLength(100)] string? DocuSignEnvelopeId = null);

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record RejectOfferRequest(
    [Required, StringLength(1000)] string Reason);

/// <summary>
/// Published to Kafka when an offer is accepted.
/// Consumed by IdentityTenant to auto-provision employee credentials and grant Jira access.
/// </summary>
public sealed record CandidateHiredIntegrationEvent(
    long CandidateId,
    string WorkEmail,
    string FirstName,
    string LastName,
    DateOnly JoiningDate,
    string Designation,
    long? DepartmentId,
    long? ProjectId,
    decimal Salary);

public sealed record ReviewOfferRequest([Required, StringLength(500)] string Reason);
public sealed record OfferReviewResponse(OfferResponse Offer, string CandidateName, string CandidateEmail, long DemandId, string DemandTitle, long? ProjectId);
