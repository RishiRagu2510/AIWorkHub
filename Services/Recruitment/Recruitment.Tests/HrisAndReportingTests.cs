using Microsoft.Extensions.Logging.Abstractions;
using Recruitment.Application.Services;
using Recruitment.Contracts;
using Recruitment.Infrastructure.Reports;
using Xunit;

namespace Recruitment.Tests;

public class HrisAndReportingTests
{
    [Fact]
    public void GenerateOfferPdf_ShouldReturnValidPdfStream()
    {
        var generator = new OfferPdfGenerator();
        var pdfBytes = generator.GenerateOfferLetter(
            offerId: 42,
            candidateName: "Elena Rostova",
            candidateEmail: "elena.rostova@example.com",
            designation: "Principal Architect",
            compensation: 2500000m,
            currency: "INR",
            joiningDate: new DateOnly(2026, 6, 1),
            expiryDate: DateTimeOffset.UtcNow.AddDays(7),
            status: "Sent",
            docuSignEnvelopeId: "DOCUSIGN_ENV_998877");

        Assert.NotNull(pdfBytes);
        Assert.True(pdfBytes.Length > 0);

        var pdfString = System.Text.Encoding.Latin1.GetString(pdfBytes);
        Assert.StartsWith("%PDF-1.4", pdfString);
        Assert.Contains("AIWorkHub - Employment Offer Letter", pdfString);
        Assert.Contains("Elena Rostova", pdfString);
        Assert.Contains("Principal Architect", pdfString);
        Assert.Contains("DOCUSIGN_ENV_998877", pdfString);
        Assert.Contains("%%EOF", pdfString);
    }

    [Fact]
    public async Task HrisImport_WithValidRows_ShouldSucceed()
    {
        var service = new HrisImportService(null!, NullLogger<HrisImportService>.Instance);

        var rows = new List<HrisEmployeeImportRow>
        {
            new(
                EmployeeId: 201,
                FullName: "Marcus Vance",
                Email: "marcus.vance@aiworkhub.internal",
                Designation: "DevOps Engineer",
                Department: "Infrastructure",
                Skills: new List<string> { "Kubernetes", "Terraform", "AWS" },
                ExperienceYears: 5.5m),
            new(
                EmployeeId: 202,
                FullName: "Aria Montgomery",
                Email: "aria.montgomery@aiworkhub.internal",
                Designation: "FullStack Engineer",
                Department: "Core Platform",
                Skills: new List<string> { "C#", "Angular", "PostgreSQL" },
                ExperienceYears: 4.0m)
        };

        var request = new HrisBulkImportRequest("Workday", rows);
        var result = await service.ImportEmployeesAsync(request);

        Assert.Equal("Workday", result.SourceSystem);
        Assert.Equal(2, result.TotalProcessed);
        Assert.Equal(2, result.TotalImported);
        Assert.Equal(0, result.FailedCount);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public async Task HrisImport_WithCsvStream_ShouldParseAndImport()
    {
        var service = new HrisImportService(null!, NullLogger<HrisImportService>.Instance);

        var csv = @"EmployeeId,FullName,Email,Designation,Department,Skills,ExperienceYears
301,David Miller,david.m@aiworkhub.internal,Data Engineer,Analytics,Python;SQL;Kafka,6.0
302,Chloe Decker,chloe.d@aiworkhub.internal,QA Lead,Quality,Playwright;C#;Selenium,8.5
";
        using var stream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(csv));

        var result = await service.ImportCsvAsync(stream, "BambooHR");

        Assert.Equal("BambooHR", result.SourceSystem);
        Assert.Equal(2, result.TotalProcessed);
        Assert.Equal(2, result.TotalImported);
        Assert.Equal(0, result.FailedCount);
    }

}
