using Recruitment.Contracts;

namespace Recruitment.Application.Services;

public interface ICandidateService
{
    Task<CandidateResponse> CreateCandidateAsync(CreateCandidateRequest request, CancellationToken ct = default);
    Task<CandidateResponse?> GetCandidateByIdAsync(long id, CancellationToken ct = default);
    Task<IReadOnlyList<CandidateResponse>> SearchCandidatesAsync(string? search, int page = 1, int pageSize = 20, CancellationToken ct = default);
}
