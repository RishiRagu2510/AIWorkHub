using Recruitment.Domain.Common;

namespace Recruitment.Domain.Entities;

public class Interview : Entity
{
    public long ApplicationId { get; private set; }
    public string RoundName { get; private set; } = "Technical Round 1";
    public DateTimeOffset ScheduledAt { get; private set; }
    public string InterviewerEmail { get; private set; } = string.Empty;
    public string MeetingLink { get; private set; } = string.Empty;
    public string? Feedback { get; private set; }
    public int? Rating { get; private set; } // 1-5
    public bool? Passed { get; private set; }

    protected Interview() { }

    public Interview(long applicationId, string roundName, DateTimeOffset scheduledAt, string interviewerEmail, string meetingLink)
    {
        ApplicationId = applicationId;
        RoundName = roundName;
        ScheduledAt = scheduledAt;
        InterviewerEmail = interviewerEmail;
        MeetingLink = meetingLink;
    }

    public void SubmitScorecard(string feedback, int rating, bool passed)
    {
        Feedback = feedback;
        Rating = Math.Clamp(rating, 1, 5);
        Passed = passed;
        Touch();
    }
}
