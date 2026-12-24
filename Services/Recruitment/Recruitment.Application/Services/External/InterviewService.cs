using Microsoft.EntityFrameworkCore;
using Recruitment.Application.Abstractions.External;
using Recruitment.Application.Abstractions.Persistence;
using Recruitment.Contracts;
using Recruitment.Domain.Entities;

namespace Recruitment.Application.Services;

public class InterviewService : IInterviewService
{
    private readonly IRecruitmentDbContext _context;
    private readonly IGoogleMeetService _googleMeetService;

    public InterviewService(IRecruitmentDbContext context, IGoogleMeetService googleMeetService)
    {
        _context = context;
        _googleMeetService = googleMeetService;
    }

    public async Task<InterviewResponse> ScheduleInterviewAsync(ScheduleInterviewRequest request, CancellationToken ct = default)
    {
        var application = await _context.Applications.FirstOrDefaultAsync(a => a.Id == request.ApplicationId, ct);
        if (application == null)
            throw new KeyNotFoundException($"Application {request.ApplicationId} not found.");

        var candidate = await _context.Candidates.FirstOrDefaultAsync(c => c.Id == application.CandidateId, ct);

        var meetingLink = request.MeetingLink;
        if (string.IsNullOrWhiteSpace(meetingLink) || meetingLink == "https://meet.google.com/xyz-recruitment")
        {
            meetingLink = await _googleMeetService.CreateMeetingSpaceAsync(
                summary: request.RoundName,
                scheduledAt: request.ScheduledAt,
                interviewerEmail: request.InterviewerEmail,
                candidateEmail: candidate?.Email,
                ct: ct);
        }

        var interview = new Interview(
            request.ApplicationId,
            request.RoundName,
            request.ScheduledAt,
            request.InterviewerEmail,
            meetingLink);

        _context.Interviews.Add(interview);
        await _context.SaveChangesAsync(ct);

        return MapToResponse(interview);
    }

    public async Task<InterviewResponse> SubmitScorecardAsync(long interviewId, SubmitScorecardRequest request, CancellationToken ct = default)
    {
        var interview = await _context.Interviews.FirstOrDefaultAsync(i => i.Id == interviewId, ct);
        if (interview == null)
            throw new KeyNotFoundException($"Interview {interviewId} not found.");

        interview.SubmitScorecard(request.Feedback, request.Rating, request.Passed);
        await _context.SaveChangesAsync(ct);

        return MapToResponse(interview);
    }

    public async Task<IReadOnlyList<InterviewResponse>> GetInterviewsByApplicationAsync(long applicationId, CancellationToken ct = default)
    {
        var items = await _context.Interviews
            .Where(i => i.ApplicationId == applicationId)
            .OrderBy(i => i.ScheduledAt)
            .ToListAsync(ct);

        return items.Select(MapToResponse).ToList();
    }

    public async Task<IReadOnlyList<InterviewResponse>> GetMyInterviewsAsync(string interviewerEmail, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(interviewerEmail))
            return Array.Empty<InterviewResponse>();

        var emailLower = interviewerEmail.Trim().ToLower();
        var items = await _context.Interviews
            .Where(i => i.InterviewerEmail != null && i.InterviewerEmail.ToLower().Contains(emailLower))
            .OrderByDescending(i => i.ScheduledAt)
            .ToListAsync(ct);

        return items.Select(MapToResponse).ToList();
    }

    private static InterviewResponse MapToResponse(Interview i) =>
        new(
            i.Id,
            i.ApplicationId,
            i.RoundName,
            i.ScheduledAt,
            i.InterviewerEmail,
            i.MeetingLink,
            i.Feedback,
            i.Rating,
            i.Passed,
            i.CreatedAt);
}
