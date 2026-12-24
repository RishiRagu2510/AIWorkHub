using Recruitment.Domain.Common;
using Recruitment.Domain.Enums;

namespace Recruitment.Domain.Entities;

public class Application : Entity
{
    public long CandidateId { get; private set; }
    public long DemandId { get; private set; }
    public ApplicationStage Stage { get; private set; } = ApplicationStage.Applied;
    public string? RejectionReason { get; private set; }
    public string? Notes { get; private set; }

    private readonly List<Interview> _interviews = new();
    public IReadOnlyCollection<Interview> Interviews => _interviews.AsReadOnly();

    public Offer? Offer { get; private set; }

    protected Application() { }

    public Application(long candidateId, long demandId, string? notes = null)
    {
        CandidateId = candidateId;
        DemandId = demandId;
        Notes = notes;
        Stage = ApplicationStage.Applied;
    }

    public void AdvanceStage(ApplicationStage nextStage, string? notes = null)
    {
        Stage = nextStage;
        if (!string.IsNullOrWhiteSpace(notes))
        {
            Notes = notes;
        }
        Touch();
    }

    public void Reject(string reason)
    {
        Stage = ApplicationStage.Rejected;
        RejectionReason = reason;
        Touch();
    }

    public void MarkPendingRejectionConfirmation(string reason)
    {
        Stage = ApplicationStage.PendingRejectionConfirmation;
        RejectionReason = reason;
        Touch();
    }

    public void AddInterview(Interview interview)
    {
        _interviews.Add(interview);
        Touch();
    }

    public void SetOffer(Offer offer)
    {
        Offer = offer;
        Touch();
    }
}
