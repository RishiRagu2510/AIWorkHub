namespace Recruitment.Application.Abstractions.Reports;

public interface IOfferPdfGenerator
{
    byte[] GenerateOfferLetter(
        long offerId,
        string candidateName,
        string candidateEmail,
        string designation,
        decimal compensation,
        string currency,
        DateOnly joiningDate,
        DateTimeOffset? expiryDate,
        string status,
        string? docuSignEnvelopeId);
}
