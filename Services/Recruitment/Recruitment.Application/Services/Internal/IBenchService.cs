using Recruitment.Contracts;

namespace Recruitment.Application.Services;

public interface IBenchService
{
    Task<IReadOnlyList<BenchCandidateMatchDto>> SearchBenchCandidatesAsync(BenchSearchRequest request, CancellationToken ct = default);
    Task<NominationResponse> NominateBenchCandidateAsync(NominateBenchRequest request, CancellationToken ct = default);
    Task<NominationResponse> ReviewNominationAsync(long nominationId, ReviewNominationRequest request, CancellationToken ct = default);
    Task<IReadOnlyList<NominationResponse>> GetNominationsByDemandAsync(long demandId, CancellationToken ct = default);
    Task<WorkforceOverviewResponse> GetWorkforceOverviewAsync(CancellationToken ct = default);
    Task<SkillsHeatmapResponse> GetSkillsHeatmapAsync(CancellationToken ct = default);
}
