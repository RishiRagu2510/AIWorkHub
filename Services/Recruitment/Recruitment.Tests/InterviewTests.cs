using Recruitment.Domain.Entities;
using Xunit;

namespace Recruitment.Tests;

public class InterviewTests
{
    [Fact]
    public void ScheduleInterview_ShouldInitializeCorrectly()
    {
        var scheduledAt = DateTimeOffset.UtcNow.AddDays(2);
        var interview = new Interview(
            applicationId: 10,
            roundName: "Technical Round 1",
            scheduledAt: scheduledAt,
            interviewerEmail: "lead.dev@aiworkhub.com",
            meetingLink: "https://meet.google.com/abc-xyz");

        Assert.Equal(10, interview.ApplicationId);
        Assert.Equal("Technical Round 1", interview.RoundName);
        Assert.Equal("lead.dev@aiworkhub.com", interview.InterviewerEmail);
        Assert.Null(interview.Passed);
    }

    [Fact]
    public void SubmitScorecard_ShouldUpdateFeedbackRatingAndPassed()
    {
        var interview = new Interview(10, "Technical Round 1", DateTimeOffset.UtcNow, "lead@aiworkhub.com", "https://meet.google.com/abc");

        interview.SubmitScorecard("Strong system design and problem solving skills", rating: 5, passed: true);

        Assert.Equal("Strong system design and problem solving skills", interview.Feedback);
        Assert.Equal(5, interview.Rating);
        Assert.True(interview.Passed);
    }
}
