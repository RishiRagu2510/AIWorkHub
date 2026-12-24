using Microsoft.EntityFrameworkCore;
using Recruitment.Application.Abstractions.Persistence;
using Recruitment.Contracts;
using Recruitment.Domain.Enums;

namespace Recruitment.Application.Services;

public interface IAnalyticsService
{
    Task<PlatformOverviewAnalyticsResponse> GetOverviewAnalyticsAsync(CancellationToken ct = default);
}

public class AnalyticsService : IAnalyticsService
{
    private readonly IRecruitmentDbContext _context;

    public AnalyticsService(IRecruitmentDbContext context)
    {
        _context = context;
    }

    public async Task<PlatformOverviewAnalyticsResponse> GetOverviewAnalyticsAsync(CancellationToken ct = default)
    {
        // 1. Demand metrics
        var demands = await _context.Demands.ToListAsync(ct);
        var totalDemands = demands.Count;
        var draft = demands.Count(d => d.Status == DemandStatus.Draft);
        var pending = demands.Count(d => d.Status == DemandStatus.PendingApproval);
        var approved = demands.Count(d => d.Status == DemandStatus.Approved);
        var internalSearch = demands.Count(d => d.Status == DemandStatus.InternalSearch);
        var openExternal = demands.Count(d => d.Status == DemandStatus.OpenExternal);
        var filled = demands.Count(d => d.Status == DemandStatus.Filled);
        var closed = demands.Count(d => d.Status == DemandStatus.Closed);
        var fillRate = totalDemands > 0 ? Math.Round((double)filled / totalDemands * 100, 1) : 0;

        var demandAnalytics = new DemandAnalyticsDto(
            totalDemands, draft, pending, approved, internalSearch, openExternal, filled, closed, fillRate);

        // 2. Bench metrics
        var nominations = await _context.BenchNominations.ToListAsync(ct);
        var activeNom = nominations.Count(n => n.Status == NominationStatus.Nominated);
        var acceptedNom = nominations.Count(n => n.Status == NominationStatus.Accepted);
        var rejectedNom = nominations.Count(n => n.Status == NominationStatus.Rejected);
        var fulfillmentRate = nominations.Count > 0 ? Math.Round((double)acceptedNom / nominations.Count * 100, 1) : 0;

        var workforceMetrics = new WorkforceBenchMetricsDto(
            TotalBenchEmployees: 0,
            ActiveNominations: activeNom,
            AcceptedNominations: acceptedNom,
            RejectedNominations: rejectedNom,
            InternalFulfillmentRate: fulfillmentRate);

        // 3. Pipeline metrics
        var totalCandidates = await _context.Candidates.CountAsync(ct);
        var applications = await _context.Applications.ToListAsync(ct);
        var totalApps = applications.Count;
        var screening = applications.Count(a => a.Stage == ApplicationStage.Screening);
        var interview = applications.Count(a => a.Stage == ApplicationStage.TechnicalInterview || a.Stage == ApplicationStage.ManagerialInterview);
        var offer = applications.Count(a => a.Stage == ApplicationStage.Offer);
        var hired = applications.Count(a => a.Stage == ApplicationStage.Hired);
        var rejected = applications.Count(a => a.Stage == ApplicationStage.Rejected);

        var pipelineMetrics = new RecruitmentPipelineMetricsDto(
            totalCandidates, totalApps, screening, interview, offer, hired, rejected);

        return new PlatformOverviewAnalyticsResponse(demandAnalytics, workforceMetrics, pipelineMetrics);
    }
}
