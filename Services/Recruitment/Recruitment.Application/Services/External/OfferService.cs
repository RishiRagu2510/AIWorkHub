using Microsoft.EntityFrameworkCore;
using Recruitment.Application.Abstractions.External;
using Recruitment.Application.Abstractions.Persistence;
using Recruitment.Application.Abstractions.Reports;
using Recruitment.Contracts;
using Recruitment.Domain.Entities;
using Recruitment.Domain.Enums;

namespace Recruitment.Application.Services;

public class OfferService : IOfferService
{
    private readonly IRecruitmentDbContext _context;
    private readonly IOfferPdfGenerator _pdfGenerator;
    private readonly IDocuSignService _docuSignService;

    public OfferService(
        IRecruitmentDbContext context,
        IOfferPdfGenerator pdfGenerator,
        IDocuSignService docuSignService)
    {
        _context = context;
        _pdfGenerator = pdfGenerator;
        _docuSignService = docuSignService;
    }

    public async Task<OfferResponse> SubmitOfferAsync(long id, CancellationToken ct = default)
    {
        var offer = await _context.Offers.FirstOrDefaultAsync(o => o.Id == id, ct)
            ?? throw new KeyNotFoundException("Offer not found.");
        offer.SubmitForApproval();
        await _context.SaveChangesAsync(ct);
        return MapToResponse(offer);
    }

    public async Task<OfferResponse> ApproveOfferAsync(long id, CancellationToken ct = default)
    {
        var offer = await _context.Offers.FirstOrDefaultAsync(o => o.Id == id, ct)
            ?? throw new KeyNotFoundException("Offer not found.");
        if (offer.Status == OfferStatus.PendingApproval)
        {
            offer.Approve();
            await _context.SaveChangesAsync(ct);
        }
        if (offer.Status != OfferStatus.Approved)
            throw new InvalidOperationException("This offer is no longer awaiting approval or sending.");
        return await SendOfferAsync(id, new SendOfferRequest(), ct);
    }

    public async Task<OfferResponse> DeclineApprovalAsync(long id, string reason, CancellationToken ct = default)
    {
        var offer = await _context.Offers.FirstOrDefaultAsync(o => o.Id == id, ct)
            ?? throw new KeyNotFoundException("Offer not found.");
        offer.DeclineApproval(reason);
        await _context.SaveChangesAsync(ct);
        return MapToResponse(offer);
    }

    public async Task<IReadOnlyList<OfferReviewResponse>> GetOfferReviewQueueAsync(CancellationToken ct = default)
    {
        var rows = await (from offer in _context.Offers
            join application in _context.Applications on offer.ApplicationId equals application.Id
            join candidate in _context.Candidates on application.CandidateId equals candidate.Id
            join demand in _context.Demands on application.DemandId equals demand.Id
            where offer.Status == OfferStatus.PendingApproval || offer.Status == OfferStatus.Approved
            orderby offer.CreatedAt
            select new { offer, candidate.FirstName, candidate.LastName, candidate.Email, demand.Id, demand.Title, demand.ProjectId }).ToListAsync(ct);
        return rows.Select(r => new OfferReviewResponse(MapToResponse(r.offer), $"{r.FirstName} {r.LastName}".Trim(), r.Email, r.Id, r.Title, r.ProjectId)).ToList();
    }

    public async Task<OfferResponse> CreateOfferAsync(CreateOfferRequest request, CancellationToken ct = default)
    {
        var application = await _context.Applications.FirstOrDefaultAsync(a => a.Id == request.ApplicationId, ct);
        if (application == null)
            throw new KeyNotFoundException($"Application {request.ApplicationId} not found.");

        var existing = await _context.Offers.FirstOrDefaultAsync(o => o.ApplicationId == request.ApplicationId, ct);
        if (existing != null)
            throw new InvalidOperationException($"An offer already exists for Application {request.ApplicationId}.");

        var offer = new Offer(
            request.ApplicationId,
            request.Compensation,
            request.Currency,
            request.Designation,
            request.JoiningDate,
            request.ExpiryDate);

        _context.Offers.Add(offer);
        application.AdvanceStage(ApplicationStage.Offer, $"Offer drafted with CTC {request.Compensation} {request.Currency}");

        await _context.SaveChangesAsync(ct);
        return MapToResponse(offer);
    }

    public async Task<OfferResponse> SendOfferAsync(long offerId, SendOfferRequest request, CancellationToken ct = default)
    {
        var offer = await _context.Offers.FirstOrDefaultAsync(o => o.Id == offerId, ct);
        if (offer == null)
            throw new KeyNotFoundException($"Offer {offerId} not found.");

        if (offer.Status != OfferStatus.Approved)
            throw new InvalidOperationException("Portfolio manager approval is required before sending an offer.");
        if (!string.IsNullOrWhiteSpace(request.DocuSignEnvelopeId))
            throw new ArgumentException("Signature envelopes must be created by the offer service.");

        var application = await _context.Applications.FirstOrDefaultAsync(a => a.Id == offer.ApplicationId, ct);
        var candidate = application != null ? await _context.Candidates.FirstOrDefaultAsync(c => c.Id == application.CandidateId, ct) : null;

        var candidateName = candidate != null ? $"{candidate.FirstName} {candidate.LastName}".Trim() : "Valued Candidate";
        var candidateEmail = candidate?.Email ?? "candidate@example.com";

        if (candidate == null || string.IsNullOrWhiteSpace(candidate.Email))
            throw new InvalidOperationException("Candidate contact details are required.");
        var pdfBytes = _pdfGenerator.GenerateOfferLetter(offer.Id, candidateName, candidateEmail,
            offer.Designation, offer.Compensation, offer.Currency, offer.JoiningDate, offer.ExpiryDate, "Approved", null);
        var envelopeId = await _docuSignService.SendOfferEnvelopeAsync(candidateEmail, candidateName, pdfBytes, $"Employment_Offer_{offer.Id}", ct);

        offer.SendOffer(envelopeId);

        await _context.SaveChangesAsync(ct);
        return MapToResponse(offer);
    }

    public async Task<OfferResponse> AcceptOfferAsync(long offerId, CancellationToken ct = default)
    {
        var offer = await _context.Offers.FirstOrDefaultAsync(o => o.Id == offerId, ct)
            ?? throw new KeyNotFoundException("Offer not found.");
        return await CompleteSignedOfferAsync(offer, ct);
    }

    private async Task<OfferResponse> CompleteSignedOfferAsync(Offer offer, CancellationToken ct)
    {
        if (offer.Status == OfferStatus.Accepted) return MapToResponse(offer);
        if (offer.Status != OfferStatus.Sent || string.IsNullOrWhiteSpace(offer.DocuSignEnvelopeId))
            throw new InvalidOperationException("Only sent offers with a completed signature can be accepted.");
        var envelopeStatus = await _docuSignService.GetEnvelopeStatusAsync(offer.DocuSignEnvelopeId, ct);
        if (!string.Equals(envelopeStatus, "completed", StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("The candidate has not completed signing the offer.");

        var application = await _context.Applications.IgnoreQueryFilters().FirstOrDefaultAsync(a => a.Id == offer.ApplicationId && a.TenantId == offer.TenantId, ct);
        if (application == null)
            throw new KeyNotFoundException($"Associated application {offer.ApplicationId} not found.");

        var candidate = await _context.Candidates.IgnoreQueryFilters().FirstOrDefaultAsync(c => c.Id == application.CandidateId && c.TenantId == offer.TenantId, ct);
        if (candidate == null)
            throw new KeyNotFoundException($"Associated candidate {application.CandidateId} not found.");

        var demand = await _context.Demands.IgnoreQueryFilters().FirstOrDefaultAsync(d => d.Id == application.DemandId && d.TenantId == offer.TenantId, ct);
        if (demand == null)
            throw new KeyNotFoundException($"Associated demand {application.DemandId} not found.");

        // 1. Mark offer as accepted
        offer.MarkAccepted();

        // 2. Mark application stage as Hired
        application.AdvanceStage(ApplicationStage.Hired, "Candidate accepted offer");

        // 3. Mark the demand as Closed (Hired External) and remove any posted jobs for it
        demand.MarkFilled("Hired External");

        var postings = await _context.JobPostings
            .IgnoreQueryFilters()
            .Where(p => p.DemandId == demand.Id && p.TenantId == offer.TenantId)
            .ToListAsync(ct);
        if (postings.Count > 0)
        {
            _context.JobPostings.RemoveRange(postings);
        }

        // Persist the event in the same transaction as the hiring state; no broker call here.
        var hiredEvent = new Messaging.Events.CandidateHiredEvent
        {
            EventId = Guid.NewGuid(),
            OfferId = offer.Id,
            TenantId = candidate.TenantId,
            CandidateId = candidate.Id,
            WorkEmail = candidate.Email,
            FirstName = candidate.FirstName,
            LastName = candidate.LastName,
            JoiningDate = offer.JoiningDate,
            Designation = offer.Designation,
            DepartmentId = demand.DepartmentId,
            ProjectId = demand.ProjectId,
            Salary = offer.Compensation,
            OccurredAt = DateTimeOffset.UtcNow
        };

        var outboxMsg = new Recruitment.Domain.Messaging.HiringOutboxMessage
        {
            EventId = hiredEvent.EventId,
            OfferId = offer.Id,
            Payload = System.Text.Json.JsonSerializer.Serialize(hiredEvent)
        };
        _context.HiringOutbox.Add(outboxMsg);
        if (outboxMsg.TenantId <= 0 && offer.TenantId > 0)
        {
            ((DbContext)_context).Entry(outboxMsg).Property(e => e.TenantId).CurrentValue = offer.TenantId;
        }
        await _context.SaveChangesAsync(ct);

        return MapToResponse(offer);
    }

    public async Task<OfferResponse> RejectOfferAsync(long offerId, RejectOfferRequest request, CancellationToken ct = default)
    {
        var offer = await _context.Offers.FirstOrDefaultAsync(o => o.Id == offerId, ct);
        if (offer == null)
            throw new KeyNotFoundException($"Offer {offerId} not found.");

        offer.MarkRejected(request.Reason);
        await _context.SaveChangesAsync(ct);

        return MapToResponse(offer);
    }

    public async Task<OfferResponse?> GetOfferByIdAsync(long id, CancellationToken ct = default)
    {
        var offer = await _context.Offers.FirstOrDefaultAsync(o => o.Id == id, ct);
        return offer == null ? null : MapToResponse(offer);
    }

    public async Task<OfferResponse?> GetOfferByApplicationIdAsync(long applicationId, CancellationToken ct = default)
    {
        var offer = await _context.Offers.FirstOrDefaultAsync(o => o.ApplicationId == applicationId, ct);
        return offer == null ? null : MapToResponse(offer);
    }

    public async Task<byte[]> GenerateOfferPdfAsync(long offerId, CancellationToken ct = default)
    {
        var offer = await _context.Offers.FirstOrDefaultAsync(o => o.Id == offerId, ct);
        if (offer == null)
            throw new KeyNotFoundException($"Offer {offerId} not found.");

        var application = await _context.Applications.FirstOrDefaultAsync(a => a.Id == offer.ApplicationId && a.TenantId == offer.TenantId, ct);
        if (application == null)
            throw new KeyNotFoundException($"Associated application {offer.ApplicationId} not found.");

        var candidate = await _context.Candidates.FirstOrDefaultAsync(c => c.Id == application.CandidateId && c.TenantId == offer.TenantId, ct);
        if (candidate == null)
            throw new KeyNotFoundException($"Associated candidate {application.CandidateId} not found.");

        var candidateName = $"{candidate.FirstName} {candidate.LastName}".Trim();

        return _pdfGenerator.GenerateOfferLetter(
            offer.Id,
            candidateName,
            candidate.Email,
            offer.Designation,
            offer.Compensation,
            offer.Currency,
            offer.JoiningDate,
            offer.ExpiryDate,
            offer.Status.ToString(),
            offer.DocuSignEnvelopeId);
    }

    private static OfferResponse MapToResponse(Offer o) =>
        new(
            o.Id,
            o.ApplicationId,
            o.Compensation,
            o.Currency,
            o.Designation,
            o.JoiningDate,
            o.ExpiryDate,
            o.Status.ToString(),
            o.DocuSignEnvelopeId,
            o.RejectionReason);

    public async Task HandleDocuSignWebhookAsync(string envelopeId, string status, CancellationToken ct = default)
    {
        var normalized = status.Trim().ToLowerInvariant();
        if (normalized != "completed" && normalized != "envelope-completed")
            return;

        var offer = await _context.Offers
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(o => o.DocuSignEnvelopeId == envelopeId, ct);
        if (offer == null || offer.Status == OfferStatus.Accepted) return;
        await CompleteSignedOfferAsync(offer, ct);
    }
}
