using Recruitment.Contracts;

namespace Recruitment.Application.Services;

public interface IJobPostingService
{
    Task<JobPostingResponse> CreateJobPostingAsync(CreateJobPostingRequest request, CancellationToken ct = default);
    Task<JobPostingResponse> PublishJobPostingAsync(long jobPostingId, CancellationToken ct = default);
    Task<IReadOnlyList<JobPostingResponse>> GetPublishedJobsAsync(CancellationToken ct = default);
    Task<IReadOnlyList<JobPostingResponse>> GetPendingJobsAsync(CancellationToken ct = default);
    Task<JobPostingResponse?> GetJobPostingByIdAsync(long id, CancellationToken ct = default);
}
