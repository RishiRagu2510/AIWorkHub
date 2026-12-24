using Microsoft.EntityFrameworkCore;
using Recruitment.Application.Abstractions.External;
using Recruitment.Application.Abstractions.Persistence;
using Recruitment.Contracts;
using Recruitment.Domain.Enums;

namespace Recruitment.Application.Services;

public class ApplicationService : IApplicationService
{
    private readonly IRecruitmentDbContext _context;
    private readonly IEmailService _emailService;

    public ApplicationService(IRecruitmentDbContext context, IEmailService emailService)
    {
        _context = context;
        _emailService = emailService;
    }

    public async Task<ApplicationResponse> ApplyAsync(CreateApplicationRequest request, CancellationToken ct = default)
    {
        var candidate = await _context.Candidates.IgnoreQueryFilters().FirstOrDefaultAsync(c => c.Id == request.CandidateId, ct);
        if (candidate == null)
            throw new KeyNotFoundException($"Candidate {request.CandidateId} not found.");

        var demand = await _context.Demands
            .IgnoreQueryFilters()
            .Include(d => d.Skills)
            .FirstOrDefaultAsync(d => d.Id == request.DemandId, ct);
        if (demand == null)
            throw new KeyNotFoundException($"Demand {request.DemandId} not found.");

        var existing = await _context.Applications
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(a => a.CandidateId == request.CandidateId && a.DemandId == request.DemandId, ct);

        if (existing != null)
            throw new InvalidOperationException($"Candidate has already applied for Demand {request.DemandId} (Status: {existing.Stage}).");

        var application = new Recruitment.Domain.Entities.Application(request.CandidateId, request.DemandId, request.Notes);

        if (request.AtsScore.HasValue)
        {
            if (request.AtsScore.Value > 65m)
            {
                application.AdvanceStage(ApplicationStage.TechnicalInterview);
            }
            else
            {
                application.MarkPendingRejectionConfirmation(
                    $"ATS score {request.AtsScore.Value:0.##}% is below the 65% screening threshold.");
            }
        }
        else if (demand.Skills.Count > 0 && !string.IsNullOrWhiteSpace(candidate.ExtractedSkills))
        {
            static string Norm(string s) => new string(s.ToLowerInvariant().Where(char.IsLetterOrDigit).ToArray());
            var candNorms = candidate.ExtractedSkills
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Select(Norm)
                .Where(s => s.Length > 0)
                .ToList();
            var reqNorms = demand.Skills
                .Select(s => Norm(s.SkillName ?? string.Empty))
                .Where(s => s.Length > 0)
                .ToList();
            if (reqNorms.Count > 0)
            {
                var matchedCount = reqNorms.Count(r => candNorms.Any(c => c == r || (r.Length >= 2 && (c.Contains(r) || r.Contains(c)))));
                var atsScore = (int)Math.Round(matchedCount * 100.0 / reqNorms.Count);
                if (atsScore > 65)
                {
                    application.AdvanceStage(ApplicationStage.Screening, $"Auto-advanced to Screening (ATS skill match {atsScore}%)");
                }
            }
        }

        _context.Applications.Add(application);
        if (application.TenantId <= 0)
        {
            var resolvedTenantId = demand.TenantId > 0 ? demand.TenantId : (candidate.TenantId > 0 ? candidate.TenantId : 1);
            ((DbContext)_context).Entry(application).Property(e => e.TenantId).CurrentValue = resolvedTenantId;
        }
        await _context.SaveChangesAsync(ct);

        var roleTitle = string.IsNullOrWhiteSpace(demand.Title) ? $"Demand D-{demand.Id}" : demand.Title;
        var appliedBody = application.Stage == ApplicationStage.Screening
            ? $"Hi {candidate.FirstName},\n\nThank you for applying for {roleTitle}. Your profile has been shortlisted and moved to Screening.\n\nBest regards,\nTalentDemand Team"
            : $"Hi {candidate.FirstName},\n\nThank you for applying for {roleTitle}. We have received your application and will review it shortly.\n\nBest regards,\nTalentDemand Team";
        await _emailService.SendEmailAsync(candidate.Email, $"Application Received: {roleTitle}", appliedBody, ct);

        return MapToResponse(application, candidate.FirstName + " " + candidate.LastName, candidate.Email);
    }

    public async Task<ApplicationResponse> AdvanceStageAsync(long applicationId, AdvanceStageRequest request, CancellationToken ct = default)
    {
        var application = await _context.Applications.FirstOrDefaultAsync(a => a.Id == applicationId, ct);
        if (application == null)
            throw new KeyNotFoundException($"Application {applicationId} not found.");

        if (!Enum.TryParse<ApplicationStage>(request.NextStage, true, out var nextStage))
            throw new ArgumentException($"Invalid application stage '{request.NextStage}'.");

        if (nextStage == ApplicationStage.Hired)
            throw new InvalidOperationException("Hired status is set automatically after the candidate signs the approved offer.");
        application.AdvanceStage(nextStage, request.Notes);
        await _context.SaveChangesAsync(ct);

        var details = await GetApplicationDetailsAsync(application, ct);
        await _emailService.SendEmailAsync(
            details.CandidateEmail,
            $"Application Update: Demand D-{details.DemandId}",
            $"Hi {details.CandidateName},\n\nCongratulations! Your application for Demand D-{details.DemandId} has been selected for the next round: {nextStage}.\n\nBest regards,\nTalentDemand Team",
            ct);
        return details;
    }

    public async Task<ApplicationResponse> RejectAsync(long applicationId, RejectApplicationRequest request, CancellationToken ct = default)
    {
        var application = await _context.Applications.FirstOrDefaultAsync(a => a.Id == applicationId, ct);
        if (application == null)
            throw new KeyNotFoundException($"Application {applicationId} not found.");

        application.Reject(request.Reason);
        await _context.SaveChangesAsync(ct);

        var details = await GetApplicationDetailsAsync(application, ct);
        await _emailService.SendEmailAsync(
            details.CandidateEmail,
            $"Application Update: Demand D-{details.DemandId}",
            $"Hi {details.CandidateName},\n\nThank you for your interest in Demand D-{details.DemandId}. Unfortunately, we will not be moving forward with your application at this time.\n\nBest regards,\nTalentDemand Team",
            ct);
        return details;
    }

    public async Task<ApplicationResponse> ConfirmRejectionAsync(long applicationId, RejectApplicationRequest? request = null, CancellationToken ct = default)
    {
        var application = await _context.Applications.FirstOrDefaultAsync(a => a.Id == applicationId, ct);
        if (application == null)
            throw new KeyNotFoundException($"Application {applicationId} not found.");

        if (application.Stage != ApplicationStage.PendingRejectionConfirmation)
            throw new InvalidOperationException($"Application {applicationId} is in stage '{application.Stage}' and is not awaiting rejection confirmation.");

        var reason = !string.IsNullOrWhiteSpace(request?.Reason)
            ? request.Reason
            : application.RejectionReason ?? "Rejected after ATS screening.";

        application.Reject(reason);
        await _context.SaveChangesAsync(ct);

        return await GetApplicationDetailsAsync(application, ct);
    }

    public async Task<ApplicationResponse?> GetApplicationByIdAsync(long id, CancellationToken ct = default)
    {
        var application = await _context.Applications.FirstOrDefaultAsync(a => a.Id == id, ct);
        if (application == null) return null;

        return await GetApplicationDetailsAsync(application, ct);
    }

    public async Task<IReadOnlyList<ApplicationResponse>> GetApplicationsByDemandAsync(long demandId, CancellationToken ct = default)
    {
        var apps = await _context.Applications
            .Where(a => a.DemandId == demandId)
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync(ct);

        var candidateIds = apps.Select(a => a.CandidateId).Distinct().ToList();
        var candidates = await _context.Candidates
            .Where(c => candidateIds.Contains(c.Id))
            .ToDictionaryAsync(c => c.Id, ct);

        return apps.Select(a =>
        {
            candidates.TryGetValue(a.CandidateId, out var cand);
            var name = cand != null ? $"{cand.FirstName} {cand.LastName}" : null;
            var email = cand?.Email;
            return MapToResponse(a, name, email);
        }).ToList();
    }

    private async Task<ApplicationResponse> GetApplicationDetailsAsync(Recruitment.Domain.Entities.Application application, CancellationToken ct)
    {
        var candidate = await _context.Candidates.FirstOrDefaultAsync(c => c.Id == application.CandidateId, ct);
        var name = candidate != null ? $"{candidate.FirstName} {candidate.LastName}" : null;
        var email = candidate?.Email;
        return MapToResponse(application, name, email);
    }

    private static ApplicationResponse MapToResponse(Recruitment.Domain.Entities.Application a, string? candidateName, string? candidateEmail) =>
        new(
            a.Id,
            a.CandidateId,
            a.DemandId,
            a.Stage.ToString(),
            a.Notes,
            a.RejectionReason,
            a.CreatedAt,
            candidateName,
            candidateEmail);
}
