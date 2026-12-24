using Recruitment.Domain.Entities;
using Recruitment.Domain.Enums;
using Xunit;

namespace Recruitment.Tests;

public class OfferTests
{
    [Fact]
    public void CreateOffer_ShouldStartInDraftStatus()
    {
        var offer = new Offer(
            applicationId: 10,
            compensation: 1800000m,
            currency: "INR",
            designation: "Senior .NET Engineer",
            joiningDate: DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(1)),
            expiryDate: DateTimeOffset.UtcNow.AddDays(7));

        Assert.Equal(OfferStatus.Draft, offer.Status);
        Assert.Equal(1800000m, offer.Compensation);
        Assert.Equal("INR", offer.Currency);
        Assert.Equal("Senior .NET Engineer", offer.Designation);
    }

    [Fact]
    public void SendOffer_ShouldSetDocuSignEnvelopeIdAndSentStatus()
    {
        var offer = new Offer(10, 1500000m, "INR", "Software Engineer", DateOnly.FromDateTime(DateTime.UtcNow.AddDays(15)), null);

        offer.SubmitForApproval();
        offer.Approve();
        offer.SendOffer("DOCUSIGN_ENV_12345");

        Assert.Equal(OfferStatus.Sent, offer.Status);
        Assert.Equal("DOCUSIGN_ENV_12345", offer.DocuSignEnvelopeId);
    }

    [Fact]
    public void AcceptOffer_FromSent_ShouldTransitionToAccepted()
    {
        var offer = new Offer(10, 1500000m, "INR", "Software Engineer", DateOnly.FromDateTime(DateTime.UtcNow.AddDays(15)), null);
        offer.SubmitForApproval();
        offer.Approve();
        offer.SendOffer("DOCUSIGN_ENV_12345");

        offer.MarkAccepted();

        Assert.Equal(OfferStatus.Accepted, offer.Status);
    }

    [Fact]
    public void AcceptOffer_FromDraft_ShouldThrowInvalidOperationException()
    {
        var offer = new Offer(10, 1500000m, "INR", "Software Engineer", DateOnly.FromDateTime(DateTime.UtcNow.AddDays(15)), null);

        Assert.Throws<InvalidOperationException>(() => offer.MarkAccepted());
    }

    [Fact]
    public void RejectOffer_ShouldSetRejectedStatusAndReason()
    {
        var offer = new Offer(10, 1500000m, "INR", "Software Engineer", DateOnly.FromDateTime(DateTime.UtcNow.AddDays(15)), null);
        offer.SubmitForApproval();
        offer.Approve();
        offer.SendOffer("DOCUSIGN_ENV_12345");

        offer.MarkRejected("Candidate accepted another offer");

        Assert.Equal(OfferStatus.Rejected, offer.Status);
        Assert.Equal("Candidate accepted another offer", offer.RejectionReason);
    }
}
