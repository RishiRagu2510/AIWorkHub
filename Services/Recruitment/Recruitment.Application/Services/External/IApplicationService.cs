using Recruitment.Contracts;

namespace Recruitment.Application.Services;

public interface IApplicationService
{
    Task<ApplicationResponse> ApplyAsync(CreateApplicationRequest request, CancellationToken ct = default);
    Task<ApplicationResponse> AdvanceStageAsync(long applicationId, AdvanceStageRequest request, CancellationToken ct = default);
    Task<ApplicationResponse> RejectAsync(long applicationId, RejectApplicationRequest request, CancellationToken ct = default);
    Task<ApplicationResponse> ConfirmRejectionAsync(long applicationId, RejectApplicationRequest? request = null, CancellationToken ct = default);
    Task<ApplicationResponse?> GetApplicationByIdAsync(long id, CancellationToken ct = default);
    Task<IReadOnlyList<ApplicationResponse>> GetApplicationsByDemandAsync(long demandId, CancellationToken ct = default);
}
