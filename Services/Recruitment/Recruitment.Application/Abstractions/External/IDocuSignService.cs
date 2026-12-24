namespace Recruitment.Application.Abstractions.External;

public interface IDocuSignService
{
    Task<string> GetEnvelopeStatusAsync(string envelopeId, CancellationToken ct = default);
    Task<string> SendOfferEnvelopeAsync(
        string candidateEmail,
        string candidateName,
        byte[] offerPdfBytes,
        string documentTitle,
        CancellationToken ct = default);
}
