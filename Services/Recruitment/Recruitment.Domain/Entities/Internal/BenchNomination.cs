using Recruitment.Domain.Common;
using Recruitment.Domain.Enums;

namespace Recruitment.Domain.Entities;

public class BenchNomination : Entity
{
    public long DemandId { get; private set; }
    public long EmployeeId { get; private set; }
    public string EmployeeName { get; private set; } = string.Empty;
    public string EmployeeEmail { get; private set; } = string.Empty;
    public decimal MatchScore { get; private set; } // 0 - 100 percentage
    public string MatchedSkills { get; private set; } = string.Empty;
    public NominationStatus Status { get; private set; } = NominationStatus.Nominated;
    public string? ReviewNotes { get; private set; }
    public DateTimeOffset? ReviewedAt { get; private set; }

    protected BenchNomination() { }

    public BenchNomination(
        long demandId,
        long employeeId,
        string employeeName,
        string employeeEmail,
        decimal matchScore,
        string matchedSkills)
    {
        DemandId = demandId;
        EmployeeId = employeeId;
        EmployeeName = employeeName;
        EmployeeEmail = employeeEmail;
        MatchScore = Math.Clamp(matchScore, 0, 100);
        MatchedSkills = matchedSkills;
        Status = NominationStatus.Nominated;
    }

    public void Accept(string? notes = null)
    {
        Status = NominationStatus.Accepted;
        ReviewNotes = notes;
        ReviewedAt = DateTimeOffset.UtcNow;
        Touch();
    }

    public void Reject(string reason)
    {
        Status = NominationStatus.Rejected;
        ReviewNotes = reason;
        ReviewedAt = DateTimeOffset.UtcNow;
        Touch();
    }

    public void Withdraw()
    {
        Status = NominationStatus.Withdrawn;
        Touch();
    }
}
