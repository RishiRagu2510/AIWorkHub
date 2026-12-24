using Recruitment.Contracts;

namespace Recruitment.Application.Services;

public interface IInterviewService
{
    Task<InterviewResponse> ScheduleInterviewAsync(ScheduleInterviewRequest request, CancellationToken ct = default);
    Task<InterviewResponse> SubmitScorecardAsync(long interviewId, SubmitScorecardRequest request, CancellationToken ct = default);
    Task<IReadOnlyList<InterviewResponse>> GetInterviewsByApplicationAsync(long applicationId, CancellationToken ct = default);
    Task<IReadOnlyList<InterviewResponse>> GetMyInterviewsAsync(string interviewerEmail, CancellationToken ct = default);
}
