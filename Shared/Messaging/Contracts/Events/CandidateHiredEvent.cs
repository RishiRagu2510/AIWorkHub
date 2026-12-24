namespace Messaging.Events;

public sealed class CandidateHiredEvent
{
    public Guid EventId { get; init; }
    public long OfferId { get; init; }
    public string EventType { get; init; } = "CANDIDATE_HIRED";
    public long TenantId { get; init; }
    public long CandidateId { get; init; }
    public string WorkEmail { get; init; } = string.Empty;
    public string FirstName { get; init; } = string.Empty;
    public string LastName { get; init; } = string.Empty;
    public DateOnly JoiningDate { get; init; }
    public string Designation { get; init; } = string.Empty;
    public long? DepartmentId { get; init; }
    public long? ProjectId { get; init; }
    public decimal Salary { get; init; }
    public DateTimeOffset OccurredAt { get; init; } = DateTimeOffset.UtcNow;
}
