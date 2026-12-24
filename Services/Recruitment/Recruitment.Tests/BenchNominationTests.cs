using Recruitment.Domain.Entities;
using Recruitment.Domain.Enums;
using Xunit;

namespace Recruitment.Tests;

public class BenchNominationTests
{
    [Fact]
    public void NominateBenchCandidate_ShouldDefaultToNominatedStatus()
    {
        var nomination = new BenchNomination(
            demandId: 10,
            employeeId: 101,
            employeeName: "Alex Mercer",
            employeeEmail: "alex@aiworkhub.internal",
            matchScore: 92.5m,
            matchedSkills: ".NET, C#, PostgreSQL");

        Assert.Equal(NominationStatus.Nominated, nomination.Status);
        Assert.Equal(92.5m, nomination.MatchScore);
        Assert.Equal(101, nomination.EmployeeId);
    }

    [Fact]
    public void AcceptNomination_ShouldSetAcceptedStatusAndReviewTimestamp()
    {
        var nomination = new BenchNomination(10, 101, "Alex", "alex@aiworkhub.internal", 90m, ".NET");
        
        nomination.Accept("Great fit for the sprint requirements");

        Assert.Equal(NominationStatus.Accepted, nomination.Status);
        Assert.Equal("Great fit for the sprint requirements", nomination.ReviewNotes);
        Assert.NotNull(nomination.ReviewedAt);
    }

    [Fact]
    public void RejectNomination_ShouldSetRejectedStatus()
    {
        var nomination = new BenchNomination(10, 101, "Alex", "alex@aiworkhub.internal", 90m, ".NET");

        nomination.Reject("Skills not senior enough");

        Assert.Equal(NominationStatus.Rejected, nomination.Status);
        Assert.Equal("Skills not senior enough", nomination.ReviewNotes);
    }
}
