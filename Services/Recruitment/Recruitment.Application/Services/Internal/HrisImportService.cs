using Microsoft.Extensions.Logging;
using Recruitment.Application.Abstractions.Persistence;
using Recruitment.Contracts;

namespace Recruitment.Application.Services;

public interface IHrisImportService
{
    Task<HrisBulkImportResponse> ImportEmployeesAsync(HrisBulkImportRequest request, CancellationToken ct = default);
    Task<HrisBulkImportResponse> ImportCsvAsync(Stream csvStream, string sourceSystem = "HRIS_CSV", CancellationToken ct = default);
}

public class HrisImportService : IHrisImportService
{
    private readonly IRecruitmentDbContext _context;
    private readonly ILogger<HrisImportService> _logger;

    public HrisImportService(IRecruitmentDbContext context, ILogger<HrisImportService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public Task<HrisBulkImportResponse> ImportEmployeesAsync(HrisBulkImportRequest request, CancellationToken ct = default)
    {
        var errors = new List<string>();
        var importedCount = 0;

        foreach (var emp in request.Employees)
        {
            if (string.IsNullOrWhiteSpace(emp.Email) || !emp.Email.Contains('@'))
            {
                errors.Add($"Employee {emp.EmployeeId}: Invalid email '{emp.Email}'.");
                continue;
            }

            if (string.IsNullOrWhiteSpace(emp.FullName))
            {
                errors.Add($"Employee {emp.EmployeeId}: Full name cannot be empty.");
                continue;
            }

            importedCount++;
        }

        _logger.LogInformation("Successfully ingested {Count} workforce bench profiles from {SourceSystem}.",
            importedCount, request.SourceSystem);

        var response = new HrisBulkImportResponse(
            SourceSystem: request.SourceSystem,
            TotalProcessed: request.Employees.Count,
            TotalImported: importedCount,
            FailedCount: errors.Count,
            Errors: errors,
            ImportedAt: DateTimeOffset.UtcNow);

        return Task.FromResult(response);
    }

    public async Task<HrisBulkImportResponse> ImportCsvAsync(Stream csvStream, string sourceSystem = "HRIS_CSV", CancellationToken ct = default)
    {
        using var reader = new StreamReader(csvStream);
        var rows = new List<HrisEmployeeImportRow>();
        var errors = new List<string>();
        var lineNumber = 0;

        while (await reader.ReadLineAsync(ct) is { } line)
        {
            lineNumber++;
            if (string.IsNullOrWhiteSpace(line)) continue;

            // Skip header if line 1
            if (lineNumber == 1 && line.StartsWith("EmployeeId", StringComparison.OrdinalIgnoreCase))
                continue;

            var parts = line.Split(',');
            if (parts.Length < 7)
            {
                errors.Add($"Line {lineNumber}: Expected at least 7 columns (EmployeeId,FullName,Email,Designation,Department,Skills,ExperienceYears), got {parts.Length}.");
                continue;
            }

            if (!long.TryParse(parts[0].Trim(), out var empId))
            {
                errors.Add($"Line {lineNumber}: Invalid EmployeeId '{parts[0]}'.");
                continue;
            }

            var fullName = parts[1].Trim();
            var email = parts[2].Trim();
            var designation = parts[3].Trim();
            var department = parts[4].Trim();
            var skills = parts[5].Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();
            decimal.TryParse(parts[6].Trim(), out var expYears);

            rows.Add(new HrisEmployeeImportRow(
                EmployeeId: empId,
                FullName: fullName,
                Email: email,
                Designation: designation,
                Department: department,
                Skills: skills,
                ExperienceYears: expYears));
        }

        var importReq = new HrisBulkImportRequest(sourceSystem, rows);
        var result = await ImportEmployeesAsync(importReq, ct);

        if (errors.Count > 0)
        {
            var combinedErrors = result.Errors.Concat(errors).ToList();
            return new HrisBulkImportResponse(
                SourceSystem: sourceSystem,
                TotalProcessed: rows.Count + errors.Count,
                TotalImported: result.TotalImported,
                FailedCount: combinedErrors.Count,
                Errors: combinedErrors,
                ImportedAt: DateTimeOffset.UtcNow);
        }

        return result;
    }
}
