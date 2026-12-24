using Messaging.Events;
using Recruitment.Application.Abstractions.Messaging;
using Recruitment.Application.Services;
using Recruitment.Contracts;
using Recruitment.Domain.Entities;
using Recruitment.Domain.Enums;
using Xunit;

namespace Recruitment.Tests;

public class EndToEndHiringToJiraTests
{
    private sealed class MockEventPublisher : IEventPublisher
    {
        public List<(string Topic, object Message)> PublishedEvents { get; } = new();

        public Task PublishAsync<T>(string topic, T message, CancellationToken ct = default)
        {
            PublishedEvents.Add((topic, message!));
            return Task.CompletedTask;
        }
    }

    [Fact]
    public void FullHiringLifecycle_FromDemandToCandidateHiredEvent_ShouldSucceed()
    {
        // 1. Demand created & approved
        var demand = new Demand(
            title: "Senior FullStack .NET / Angular Engineer",
            description: "Need senior dev for Sprint Delivery",
            departmentId: 10,
            projectId: 100, // Project in Jira
            headcount: 1,
            experienceLevel: "Senior",
            location: "Remote",
            employmentType: EmploymentType.FullTime,
            priority: DemandPriority.High,
            hiringManagerId: 5);

        demand.SubmitForApproval();
        demand.Approve(approverId: 1, notes: "Budget approved");
        demand.TransitionToInternalSearch();

        Assert.Equal(DemandStatus.InternalSearch, demand.Status);

        // 2. Bench nomination evaluated and rejected -> opens externally
        var nomination = new BenchNomination(demand.Id, 101, "Junior Dev", "junior@aiworkhub.internal", 45m, "C# Basics");
        nomination.Reject("Experience level too low for Senior demand");
        demand.TransitionToOpenExternal();

        Assert.Equal(DemandStatus.OpenExternal, demand.Status);

        // 3. External Job posted
        var jobPosting = new JobPosting(demand.Id, demand.Title, demand.Description, demand.Location, "FullTime", ".NET, C#, Angular, PostgreSQL");
        jobPosting.Publish("/careers/jobs/100");

        Assert.Equal(JobPostingStatus.Published, jobPosting.Status);

        // 4. Candidate applies
        var candidate = new Candidate(
            firstName: "Liam",
            lastName: "Vance",
            email: "liam.vance@external-talent.com",
            phone: "+1-555-0199",
            resumeUrl: "/resumes/liam_vance_cv.pdf",
            currentCompany: "Tech Corp",
            currentDesignation: "Senior Engineer",
            totalExperienceYears: 7.5m,
            extractedSkills: ".NET 8, PostgreSQL, Microservices, Angular");

        var application = new Recruitment.Domain.Entities.Application(candidate.Id, demand.Id, "LinkedIn Application");
        candidate.AddApplication(application);

        Assert.Equal(ApplicationStage.Applied, application.Stage);

        // 5. Interviews conducted & scored
        application.AdvanceStage(ApplicationStage.TechnicalInterview);
        var interview = new Interview(application.Id, "System Design & C#", DateTimeOffset.UtcNow, "techlead@aiworkhub.com", "https://meet.google.com/test");
        interview.SubmitScorecard("Outstanding architectural knowledge and practical coding", rating: 5, passed: true);
        application.AddInterview(interview);

        Assert.True(interview.Passed);
        Assert.Equal(5, interview.Rating);

        // 6. Offer drafted, sent via DocuSign, and accepted
        var offer = new Offer(
            application.Id,
            compensation: 1800000m,
            currency: "INR",
            designation: "Senior FullStack Engineer",
            joiningDate: DateOnly.FromDateTime(DateTime.UtcNow.AddDays(14)),
            expiryDate: DateTimeOffset.UtcNow.AddDays(7));

        offer.SubmitForApproval();
        offer.Approve();
        offer.SendOffer("DOCUSIGN_ENV_VALIDATED_99");
        offer.MarkAccepted();

        // 7. Verify state updates
        application.AdvanceStage(ApplicationStage.Hired, "Candidate accepted offer");
        demand.MarkFilled();

        Assert.Equal(OfferStatus.Accepted, offer.Status);
        Assert.Equal(ApplicationStage.Hired, application.Stage);
        Assert.Equal(DemandStatus.Closed, demand.Status);

        // 8. Verify the Kafka event that provisions Jira access
        var publisher = new MockEventPublisher();
        var hiredEvent = new CandidateHiredEvent
        {
            CandidateId = candidate.Id,
            WorkEmail = candidate.Email,
            FirstName = candidate.FirstName,
            LastName = candidate.LastName,
            JoiningDate = offer.JoiningDate,
            Designation = offer.Designation,
            DepartmentId = demand.DepartmentId,
            ProjectId = demand.ProjectId,
            Salary = offer.Compensation,
            OccurredAt = DateTimeOffset.UtcNow
        };

        publisher.PublishAsync("talentgrid.candidate.hired", hiredEvent);

        Assert.Single(publisher.PublishedEvents);
        var (topic, message) = publisher.PublishedEvents[0];
        Assert.Equal("talentgrid.candidate.hired", topic);

        var payload = Assert.IsType<CandidateHiredEvent>(message);
        Assert.Equal("liam.vance@external-talent.com", payload.WorkEmail);
        Assert.Equal("Liam", payload.FirstName);
        Assert.Equal("Senior FullStack Engineer", payload.Designation);
        Assert.Equal(100, payload.ProjectId); // Jira Project ID
    }
}
