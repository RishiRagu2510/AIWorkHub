namespace Recruitment.Contracts;

public sealed record DemandAnalyticsDto(
    int TotalDemands,
    int DraftDemands,
    int PendingApprovalDemands,
    int ApprovedDemands,
    int InternalSearchDemands,
    int OpenExternalDemands,
    int FilledDemands,
    int ClosedDemands,
    double FillRatePercentage);

public sealed record WorkforceBenchMetricsDto(
    int TotalBenchEmployees,
    int ActiveNominations,
    int AcceptedNominations,
    int RejectedNominations,
    double InternalFulfillmentRate);

public sealed record RecruitmentPipelineMetricsDto(
    int TotalCandidates,
    int TotalApplications,
    int InScreening,
    int InInterview,
    int OfferReleased,
    int TotalHired,
    int TotalRejected);

public sealed record PlatformOverviewAnalyticsResponse(
    DemandAnalyticsDto Demands,
    WorkforceBenchMetricsDto Workforce,
    RecruitmentPipelineMetricsDto Pipeline);
