using Recruitment.Domain.Common;
using Recruitment.Domain.Enums;

namespace Recruitment.Domain.Entities;

public class Offer : Entity
{
    public long ApplicationId { get; private set; }
    public decimal Compensation { get; private set; }
    public string Currency { get; private set; } = "INR";
    public string Designation { get; private set; } = string.Empty;
    public DateOnly JoiningDate { get; private set; }
    public DateTimeOffset? ExpiryDate { get; private set; }
    public string? DocuSignEnvelopeId { get; private set; }
    public OfferStatus Status { get; private set; } = OfferStatus.Draft;
    public string? RejectionReason { get; private set; }

    protected Offer() { }

    public Offer(long applicationId, decimal compensation, string currency, string designation, DateOnly joiningDate, DateTimeOffset? expiryDate)
    {
        ApplicationId = applicationId;
        Compensation = compensation;
        Currency = currency;
        Designation = designation;
        JoiningDate = joiningDate;
        ExpiryDate = expiryDate ?? DateTimeOffset.UtcNow.AddDays(7);
        Status = OfferStatus.Draft;
    }

    public void SubmitForApproval()
    {
        if (Status != OfferStatus.Draft && Status != OfferStatus.ApprovalDeclined)
            throw new InvalidOperationException("Only draft or declined offers can be submitted for approval.");
        Status = OfferStatus.PendingApproval;
        RejectionReason = null;
        Touch();
    }

    public void Approve()
    {
        if (Status != OfferStatus.PendingApproval)
            throw new InvalidOperationException("Only pending offers can be approved.");
        Status = OfferStatus.Approved;
        Touch();
    }

    public void DeclineApproval(string reason)
    {
        if (Status != OfferStatus.PendingApproval)
            throw new InvalidOperationException("Only pending offers can be declined.");
        if (string.IsNullOrWhiteSpace(reason) || reason.Trim().Length > 500)
            throw new ArgumentException("A decline reason between 1 and 500 characters is required.");
        Status = OfferStatus.ApprovalDeclined;
        RejectionReason = reason.Trim();
        Touch();
    }

    public void SendOffer(string? docusignEnvelopeId = null)
    {
        if (Status != OfferStatus.Approved)
            throw new InvalidOperationException("Portfolio manager approval is required before sending an offer.");
        if (string.IsNullOrWhiteSpace(docusignEnvelopeId)) throw new ArgumentException("A signature envelope is required.");
        Status = OfferStatus.Sent;
        DocuSignEnvelopeId = docusignEnvelopeId;
        Touch();
    }

    public void MarkAccepted()
    {
        if (Status != OfferStatus.Sent)
            throw new InvalidOperationException($"Cannot accept an offer in status '{Status}'.");

        Status = OfferStatus.Accepted;
        Touch();
    }

    public void MarkRejected(string reason)
    {
        if (Status != OfferStatus.Sent) throw new InvalidOperationException("Only a sent offer can be declined by a candidate.");
        if (string.IsNullOrWhiteSpace(reason)) throw new ArgumentException("A decline reason is required.");
        Status = OfferStatus.Rejected;
        RejectionReason = reason;
        Touch();
    }
}
