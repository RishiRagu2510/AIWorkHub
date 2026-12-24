using Recruitment.Domain.Common;

namespace Recruitment.Domain.Messaging;

public sealed class HiringOutboxMessage : Entity
{
    public Guid EventId { get; set; }
    public long OfferId { get; set; }
    public string Payload { get; set; } = string.Empty;
    public DateTimeOffset? PublishedAt { get; set; }
    public int Attempts { get; set; }
    public DateTimeOffset? NextAttemptAt { get; set; }
    public Guid? LeaseId { get; set; }
    public DateTimeOffset? LeaseUntil { get; set; }
    public string? LastError { get; set; }
}
