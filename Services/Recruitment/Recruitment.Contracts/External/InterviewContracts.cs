using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Recruitment.Contracts;

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record ScheduleInterviewRequest(
    long ApplicationId,
    [Required, StringLength(100)] string RoundName,
    DateTimeOffset ScheduledAt,
    [Required, EmailAddress, StringLength(320)] string InterviewerEmail,
    [StringLength(1000)] string MeetingLink = "https://meet.google.com/xyz-recruitment");

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record SubmitScorecardRequest(
    [Required, StringLength(4000)] string Feedback,
    [Range(1, 5)] int Rating,
    bool Passed);

public sealed record InterviewResponse(
    long Id,
    long ApplicationId,
    string RoundName,
    DateTimeOffset ScheduledAt,
    string InterviewerEmail,
    string MeetingLink,
    string? Feedback,
    int? Rating,
    bool? Passed,
    DateTimeOffset CreatedAt);
