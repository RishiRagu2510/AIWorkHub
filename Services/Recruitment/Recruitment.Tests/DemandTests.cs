using Recruitment.Domain.Entities;
using Recruitment.Domain.Enums;
using Xunit;

namespace Recruitment.Tests;

public class DemandTests
{
    [Fact]
    public void CreateDemand_ShouldDefaultToDraftStatus()
    {
        var demand = new Demand(
            title: "Senior Backend Engineer",
            description: "C# / .NET / Microservices",
            departmentId: 10,
            projectId: 100,
            headcount: 2,
            experienceLevel: "Senior",
            location: "Remote",
            employmentType: EmploymentType.FullTime,
            priority: DemandPriority.High,
            hiringManagerId: 42);

        Assert.Equal(DemandStatus.Draft, demand.Status);
        Assert.Equal("Senior Backend Engineer", demand.Title);
        Assert.Equal(2, demand.Headcount);
    }

    [Fact]
    public void SubmitForApproval_FromDraft_ShouldChangeStatusToPendingApproval()
    {
        var demand = new Demand("Title", "Desc", 1, 1, 1, "Mid", "Remote", EmploymentType.FullTime, DemandPriority.Medium, 1);
        
        demand.SubmitForApproval();

        Assert.Equal(DemandStatus.PendingApproval, demand.Status);
    }

    [Fact]
    public void Approve_FromPending_ShouldSetApprovedStatusAndInternalSearch()
    {
        var demand = new Demand("Title", "Desc", 1, 1, 1, "Mid", "Remote", EmploymentType.FullTime, DemandPriority.Medium, 1);
        demand.SubmitForApproval();

        demand.Approve(approverId: 99, notes: "Budget approved");
        Assert.Equal(DemandStatus.Approved, demand.Status);
        Assert.Equal(99, demand.ApprovedById);
        Assert.NotNull(demand.ApprovedAt);

        demand.TransitionToInternalSearch();
        Assert.Equal(DemandStatus.InternalSearch, demand.Status);
    }

    [Fact]
    public void SubmitForApproval_WhenNotDraft_ShouldThrowInvalidOperationException()
    {
        var demand = new Demand("Title", "Desc", 1, 1, 1, "Mid", "Remote", EmploymentType.FullTime, DemandPriority.Medium, 1);
        demand.SubmitForApproval(); // now PendingApproval

        Assert.Throws<InvalidOperationException>(() => demand.SubmitForApproval());
    }

    [Fact]
    public void InternalSearch_After7Days_ShouldAutoTransitionToOpenExternal()
    {
        var demand = new Demand("Cloud Architect", "AWS/C#", 1, 100, 1, "Senior", "Remote", EmploymentType.FullTime, DemandPriority.High, 1);
        demand.SubmitForApproval();
        demand.Approve(approverId: 10, notes: "Approved");
        demand.TransitionToInternalSearch();

        Assert.Equal(DemandStatus.InternalSearch, demand.Status);

        // Simulate 7 days and 1 hour having passed
        demand.SetInternalSearchStartedAtForTesting(DateTimeOffset.UtcNow.AddDays(-7).AddHours(-1));

        var transitioned = demand.CheckAndApplyAutoExternalTransition(TimeSpan.FromDays(7));

        Assert.True(transitioned);
        Assert.Equal(DemandStatus.OpenExternal, demand.Status);
    }

    [Fact]
    public void InternalSearch_Within7Days_ShouldRemainInInternalSearch()
    {
        var demand = new Demand("Cloud Architect", "AWS/C#", 1, 100, 1, "Senior", "Remote", EmploymentType.FullTime, DemandPriority.High, 1);
        demand.SubmitForApproval();
        demand.Approve(approverId: 10, notes: "Approved");
        demand.TransitionToInternalSearch();

        Assert.Equal(DemandStatus.InternalSearch, demand.Status);

        // Simulate only 3 days elapsed
        demand.SetInternalSearchStartedAtForTesting(DateTimeOffset.UtcNow.AddDays(-3));

        var transitioned = demand.CheckAndApplyAutoExternalTransition(TimeSpan.FromDays(7));

        Assert.False(transitioned);
        Assert.Equal(DemandStatus.InternalSearch, demand.Status);
    }
}
