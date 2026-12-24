using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Recruitment.Contracts;

public sealed record HrisEmployeeImportRow(
    [Required] long EmployeeId,
    [Required, StringLength(100)] string FullName,
    [Required, EmailAddress, StringLength(320)] string Email,
    [Required, StringLength(100)] string Designation,
    [Required, StringLength(100)] string Department,
    [Required] IReadOnlyList<string> Skills,
    [Range(0, 50)] decimal ExperienceYears,
    string Status = "BENCH_AVAILABLE",
    decimal DailyRate = 0);

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record HrisBulkImportRequest(
    [Required] string SourceSystem,
    [Required] IReadOnlyList<HrisEmployeeImportRow> Employees);

public sealed record HrisBulkImportResponse(
    string SourceSystem,
    int TotalProcessed,
    int TotalImported,
    int FailedCount,
    IReadOnlyList<string> Errors,
    DateTimeOffset ImportedAt);
