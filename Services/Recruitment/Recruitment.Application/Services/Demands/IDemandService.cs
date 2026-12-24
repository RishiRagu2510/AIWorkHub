using Recruitment.Contracts;

namespace Recruitment.Application.Services;

public interface IDemandService
{
    Task<DemandResponse> CreateDemandAsync(CreateDemandRequest request, CancellationToken ct = default);
    Task<DemandResponse> UpdateDemandAsync(long id, CreateDemandRequest request, CancellationToken ct = default);
    Task<DemandResponse> SubmitDemandAsync(long id, bool autoApprove = false, long? approverId = null, CancellationToken ct = default);
    Task<DemandResponse> ApproveDemandAsync(long id, long approverId, string? notes, string? searchType = null, CancellationToken ct = default);
    Task<DemandResponse> OpenExternalAsync(long id, CancellationToken ct = default);
    Task<DemandResponse?> GetDemandByIdAsync(long id, CancellationToken ct = default);
    Task<IReadOnlyList<DemandResponse>> SearchDemandsAsync(DemandSearchRequest request, CancellationToken ct = default);
    Task<int> ProcessExpiredInternalDemandsAsync(TimeSpan? timeout = null, CancellationToken ct = default);
    Task<int> ProcessExpiredApprovalsAsync(TimeSpan? sla = null, CancellationToken ct = default);
    Task<DemandResponse> RecordFillAsync(long id, RecordDemandFillRequest request, CancellationToken ct = default);
    Task<SuggestSkillsResponse> SuggestSkillsAsync(SuggestSkillsRequest request, CancellationToken ct = default);
    Task<TimeToFillPredictionResponse> PredictTimeToFillAsync(long id, CancellationToken ct = default);
    Task<DemandResponse> RejectDemandAsync(long id, string reason, CancellationToken ct = default);
    Task<DemandResponse> PutOnHoldAsync(long id, CancellationToken ct = default);
    Task<DemandResponse> ResumeDemandAsync(long id, string? targetStatus = null, CancellationToken ct = default);
    Task<DemandResponse> CloseDemandAsync(long id, string reason, CancellationToken ct = default);
    Task<bool> DeleteDemandAsync(long id, CancellationToken ct = default);
}
