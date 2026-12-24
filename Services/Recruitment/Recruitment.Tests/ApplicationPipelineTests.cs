using Recruitment.Domain.Entities;
using Recruitment.Domain.Enums;
using Xunit;

namespace Recruitment.Tests;

public class ApplicationPipelineTests
{
    [Fact]
    public void CreateApplication_ShouldDefaultToAppliedStage()
    {
        var app = new Recruitment.Domain.Entities.Application(candidateId: 5, demandId: 20, notes: "Referral");

        Assert.Equal(ApplicationStage.Applied, app.Stage);
        Assert.Equal(5, app.CandidateId);
        Assert.Equal(20, app.DemandId);
    }

    [Fact]
    public void AdvanceStage_ShouldUpdateStageCorrectly()
    {
        var app = new Recruitment.Domain.Entities.Application(5, 20);

        app.AdvanceStage(ApplicationStage.Screening);
        Assert.Equal(ApplicationStage.Screening, app.Stage);

        app.AdvanceStage(ApplicationStage.TechnicalInterview, "Passed screening test");
        Assert.Equal(ApplicationStage.TechnicalInterview, app.Stage);
        Assert.Equal("Passed screening test", app.Notes);

        app.AdvanceStage(ApplicationStage.ManagerialInterview);
        Assert.Equal(ApplicationStage.ManagerialInterview, app.Stage);

        app.AdvanceStage(ApplicationStage.Offer);
        Assert.Equal(ApplicationStage.Offer, app.Stage);
    }

    [Fact]
    public void RejectApplication_ShouldSetRejectedStageAndReason()
    {
        var app = new Recruitment.Domain.Entities.Application(5, 20);

        app.Reject("Did not clear system design round");

        Assert.Equal(ApplicationStage.Rejected, app.Stage);
        Assert.Equal("Did not clear system design round", app.RejectionReason);
    }

    [Fact]
    public void MarkPendingRejectionConfirmation_ShouldSetPendingStageAndReason()
    {
        var app = new Recruitment.Domain.Entities.Application(5, 20);

        app.MarkPendingRejectionConfirmation("ATS score 50% is below the 65% screening threshold.");

        Assert.Equal(ApplicationStage.PendingRejectionConfirmation, app.Stage);
        Assert.Equal("ATS score 50% is below the 65% screening threshold.", app.RejectionReason);
    }
}
