using Microsoft.EntityFrameworkCore;
using Recruitment.Application.Abstractions.External;
using Recruitment.Application.Abstractions.Reports;
using Recruitment.Application.Services;
using Recruitment.Contracts;
using Recruitment.Domain.Entities;
using Recruitment.Domain.Enums;
using Recruitment.Infrastructure.Persistence;
using Xunit;

namespace Recruitment.Tests;

public sealed class OfferWorkflowTests
{
    private sealed class Signing : IDocuSignService
    {
        public string Status = "sent";
        public int Sent;
        public bool FailSending;
        public Task<string> GetEnvelopeStatusAsync(string id, CancellationToken ct = default) => Task.FromResult(Status);
        public Task<string> SendOfferEnvelopeAsync(string email, string name, byte[] pdf, string title, CancellationToken ct = default)
        { if (FailSending) throw new IntegrationException("Test sending failure", 503); Sent++; return Task.FromResult("test-envelope"); }
    }
    private sealed class Pdf : IOfferPdfGenerator
    {
        public byte[] GenerateOfferLetter(long offerId, string candidateName, string candidateEmail, string designation, decimal compensation, string currency, DateOnly joiningDate, DateTimeOffset? expiryDate, string status, string? envelopeId) => [];
    }
    private static async Task<(RecruitmentDbContext Db, OfferService Service, Signing Provider, Offer Offer)> Setup()
    {
        var tenant = new TenantContext.TenantContext(); tenant.Set(42, 1, []);
        var db = new RecruitmentDbContext(new DbContextOptionsBuilder<RecruitmentDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options, tenant);
        var demand = new Demand("Engineer", "Description", null, null, 1, "Mid", "Remote", EmploymentType.FullTime, DemandPriority.Medium, null);
        var candidate = new Candidate("Test", "Candidate", "test@example.com", null, null, null, null, 1);
        db.AddRange(demand, candidate); await db.SaveChangesAsync();
        var application = new Recruitment.Domain.Entities.Application(candidate.Id, demand.Id, null); db.Add(application); await db.SaveChangesAsync();
        var offer = new Offer(application.Id, 1000, "USD", "Engineer", DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(1)), null);
        db.Add(offer); await db.SaveChangesAsync();
        var provider = new Signing();
        return (db, new OfferService(db, new Pdf(), provider), provider, offer);
    }
    [Fact]
    public async Task CannotSendDraftOrPendingOffer()
    {
        var (db, service, provider, offer) = await Setup(); using var _ = db;
        await Assert.ThrowsAsync<InvalidOperationException>(() => service.SendOfferAsync(offer.Id, new()));
        await service.SubmitOfferAsync(offer.Id);
        await Assert.ThrowsAsync<InvalidOperationException>(() => service.SendOfferAsync(offer.Id, new()));
        Assert.Equal(0, provider.Sent);
    }
    [Fact]
    public async Task ApprovalSendsAndVerifiedCompletionHiresExactlyOnce()
    {
        var (db, service, provider, offer) = await Setup(); using var _ = db;
        await service.SubmitOfferAsync(offer.Id);
        Assert.Single(await service.GetOfferReviewQueueAsync());
        await service.ApproveOfferAsync(offer.Id);
        Assert.Equal(1, provider.Sent);
        Assert.Equal(OfferStatus.Sent, offer.Status);
        await Assert.ThrowsAsync<InvalidOperationException>(() => service.HandleDocuSignWebhookAsync("test-envelope", "completed"));
        Assert.NotEqual(ApplicationStage.Hired, (await db.Applications.SingleAsync()).Stage);
        provider.Status = "completed";
        await service.HandleDocuSignWebhookAsync("test-envelope", "completed");
        await service.HandleDocuSignWebhookAsync("test-envelope", "completed");
        Assert.Equal(OfferStatus.Accepted, offer.Status);
        Assert.Equal(ApplicationStage.Hired, (await db.Applications.SingleAsync()).Stage);
        Assert.Single(await db.HiringOutbox.ToListAsync());
    }
    [Fact]
    public async Task DeclineRequiresReasonAndNeverSends()
    {
        var (db, service, provider, offer) = await Setup(); using var _ = db;
        await service.SubmitOfferAsync(offer.Id);
        await Assert.ThrowsAsync<ArgumentException>(() => service.DeclineApprovalAsync(offer.Id, " "));
        var result = await service.DeclineApprovalAsync(offer.Id, "Compensation requires revision");
        Assert.Equal("ApprovalDeclined", result.Status);
        Assert.Equal("Compensation requires revision", result.RejectionReason);
        Assert.Equal(0, provider.Sent);
        await Assert.ThrowsAsync<InvalidOperationException>(() => service.SendOfferAsync(offer.Id, new()));
    }
    [Fact]
    public async Task SendingFailureRetainsApprovalForRetry()
    {
        var (db, service, provider, offer) = await Setup(); using var _ = db;
        await service.SubmitOfferAsync(offer.Id); provider.FailSending = true;
        await Assert.ThrowsAsync<IntegrationException>(() => service.ApproveOfferAsync(offer.Id));
        Assert.Equal(OfferStatus.Approved, offer.Status);
        provider.FailSending = false;
        await service.ApproveOfferAsync(offer.Id);
        Assert.Equal(OfferStatus.Sent, offer.Status);
    }
}
