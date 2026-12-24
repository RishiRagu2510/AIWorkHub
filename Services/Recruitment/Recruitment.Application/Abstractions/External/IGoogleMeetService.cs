namespace Recruitment.Application.Abstractions.External;

public interface IGoogleMeetService
{
    Task<string> CreateMeetingSpaceAsync(
        string summary,
        DateTimeOffset scheduledAt,
        string interviewerEmail,
        string? candidateEmail = null,
        CancellationToken ct = default);
}
