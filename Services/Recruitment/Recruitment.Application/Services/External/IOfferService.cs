using Recruitment.Contracts;

namespace Recruitment.Application.Services;

public interface IOfferService
{
    Task<OfferResponse> SubmitOfferAsync(long id, CancellationToken ct = default);
    Task<OfferResponse> ApproveOfferAsync(long id, CancellationToken ct = default);
    Task<OfferResponse> DeclineApprovalAsync(long id, string reason, CancellationToken ct = default);
    Task<IReadOnlyList<OfferReviewResponse>> GetOfferReviewQueueAsync(CancellationToken ct = default);
    Task<OfferResponse> CreateOfferAsync(CreateOfferRequest request, CancellationToken ct = default);
    Task<OfferResponse> SendOfferAsync(long offerId, SendOfferRequest request, CancellationToken ct = default);
    Task<OfferResponse> AcceptOfferAsync(long offerId, CancellationToken ct = default);
    Task<OfferResponse> RejectOfferAsync(long offerId, RejectOfferRequest request, CancellationToken ct = default);
    Task<OfferResponse?> GetOfferByIdAsync(long id, CancellationToken ct = default);
    Task<OfferResponse?> GetOfferByApplicationIdAsync(long applicationId, CancellationToken ct = default);
    Task<byte[]> GenerateOfferPdfAsync(long offerId, CancellationToken ct = default);
    Task HandleDocuSignWebhookAsync(string envelopeId, string status, CancellationToken ct = default);
}
