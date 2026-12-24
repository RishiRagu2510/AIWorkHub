using System.Text;
using Recruitment.Application.Abstractions.Reports;

namespace Recruitment.Infrastructure.Reports;

public class OfferPdfGenerator : IOfferPdfGenerator
{
    public byte[] GenerateOfferLetter(
        long offerId,
        string candidateName,
        string candidateEmail,
        string designation,
        decimal compensation,
        string currency,
        DateOnly joiningDate,
        DateTimeOffset? expiryDate,
        string status,
        string? docuSignEnvelopeId)
    {
        var content = new StringBuilder();
        content.AppendLine("BT");
        content.AppendLine("/F1 20 Tf 50 740 Td (AIWorkHub - Employment Offer Letter) Tj");
        content.AppendLine("/F2 10 Tf 0 -25 Td (TalentGrid Enterprise Workforce & Recruitment Platform) Tj");
        content.AppendLine("/F2 10 Tf 0 -20 Td (----------------------------------------------------------------------------------------------------------------) Tj");
        
        content.AppendLine("0 -35 Td /F1 12 Tf (OFFER DETAILS) Tj");
        content.AppendLine($"0 -20 Td /F2 11 Tf (Offer Reference ID: OFR-{offerId:D6}) Tj");
        content.AppendLine($"0 -18 Td (Candidate Name: {EscapePdf(candidateName)}) Tj");
        content.AppendLine($"0 -18 Td (Candidate Email: {EscapePdf(candidateEmail)}) Tj");
        content.AppendLine($"0 -18 Td (Offered Position: {EscapePdf(designation)}) Tj");
        content.AppendLine($"0 -18 Td (Total Compensation / CTC: {compensation:N2} {EscapePdf(currency)}) Tj");
        content.AppendLine($"0 -18 Td (Anticipated Joining Date: {joiningDate:yyyy-MM-dd}) Tj");
        content.AppendLine($"0 -18 Td (Offer Validity Date: {(expiryDate.HasValue ? expiryDate.Value.ToString("yyyy-MM-dd") : "7 Days from Issuance")}) Tj");
        content.AppendLine($"0 -18 Td (Current Offer Status: {EscapePdf(status)}) Tj");

        if (!string.IsNullOrWhiteSpace(docuSignEnvelopeId))
        {
            content.AppendLine($"0 -18 Td (DocuSign Envelope Ref: {EscapePdf(docuSignEnvelopeId)}) Tj");
        }

        content.AppendLine("0 -35 Td /F1 12 Tf (TERMS OF EMPLOYMENT & PROVISIONING) Tj");
        content.AppendLine("0 -20 Td /F2 10 Tf (1. Role & Reporting: You will report to the Engineering & Delivery Management team.) Tj");
        content.AppendLine("0 -16 Td (2. Confidentiality: You will be subject to AIWorkHub standard IP and non-disclosure agreements.) Tj");
        content.AppendLine("0 -16 Td (3. Automated IT Provisioning: Upon offer acceptance, your IdentityTenant profile will be) Tj");
        content.AppendLine("0 -16 Td (   instantly provisioned with single sign-on access to Jira, Git, and enterprise tools.) Tj");

        content.AppendLine("0 -45 Td /F1 11 Tf (Candidate Signature) Tj");
        content.AppendLine("0 -16 Td /F2 10 Tf (AIWorkHub Human Capital & Talent Acquisition Team) Tj");
        content.AppendLine("0 -16 Td /F2 9 Tf (This document is digitally verifiable via AIWorkHub DocuSign Integration.) Tj");
        content.AppendLine("ET");

        var streamBytes = Encoding.Latin1.GetBytes(content.ToString());

        var sb = new StringBuilder();
        var offsets = new List<long>();

        sb.Append("%PDF-1.4\n");

        // 1 0 obj: Catalog
        offsets.Add(sb.Length);
        sb.Append("1 0 obj\n<< /Type /Catalog /Pages 2 0 R >>\nendobj\n");

        // 2 0 obj: Pages
        offsets.Add(sb.Length);
        sb.Append("2 0 obj\n<< /Type /Pages /Kids [3 0 R] /Count 1 >>\nendobj\n");

        // 3 0 obj: Page
        offsets.Add(sb.Length);
        sb.Append("3 0 obj\n<< /Type /Page /Parent 2 0 R /MediaBox [0 0 612 792] /Resources << /Font << /F1 4 0 R /F2 5 0 R >> >> /Contents 6 0 R >>\nendobj\n");

        // 4 0 obj: Font Bold
        offsets.Add(sb.Length);
        sb.Append("4 0 obj\n<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica-Bold >>\nendobj\n");

        // 5 0 obj: Font Regular
        offsets.Add(sb.Length);
        sb.Append("5 0 obj\n<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica >>\nendobj\n");

        // 6 0 obj: Stream
        offsets.Add(sb.Length);
        sb.Append($"6 0 obj\n<< /Length {streamBytes.Length} >>\nstream\n");
        var headerBytes = Encoding.Latin1.GetBytes(sb.ToString());

        var endStreamSb = new StringBuilder();
        endStreamSb.Append("\nendstream\nendobj\n");

        var xrefOffset = headerBytes.Length + streamBytes.Length + endStreamSb.Length;
        endStreamSb.Append($"xref\n0 7\n0000000000 65535 f \n");
        foreach (var offset in offsets)
        {
            endStreamSb.Append($"{offset:D10} 00000 n \n");
        }
        endStreamSb.Append($"trailer\n<< /Size 7 /Root 1 0 R >>\nstartxref\n{xrefOffset}\n%%EOF\n");

        var footerBytes = Encoding.Latin1.GetBytes(endStreamSb.ToString());

        var totalBytes = new byte[headerBytes.Length + streamBytes.Length + footerBytes.Length];
        Buffer.BlockCopy(headerBytes, 0, totalBytes, 0, headerBytes.Length);
        Buffer.BlockCopy(streamBytes, 0, totalBytes, headerBytes.Length, streamBytes.Length);
        Buffer.BlockCopy(footerBytes, 0, totalBytes, headerBytes.Length + streamBytes.Length, footerBytes.Length);

        return totalBytes;
    }

    private static string EscapePdf(string input)
    {
        if (string.IsNullOrEmpty(input)) return string.Empty;
        return input.Replace("\\", "\\\\").Replace("(", "\\(").Replace(")", "\\)");
    }
}
