using System.Text.Json;
using Jira.Infrastructure.Persistence;
using Kafka;
using Messaging.Events;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Jira.Api.Notifications;

public sealed class EmployeeNotificationConsumer(
    IOptions<KafkaOptions> options,
    IServiceScopeFactory scopes,
    ILogger<EmployeeNotificationConsumer> logger)
    : ReliableAuditConsumer(options, logger)
{
    protected override string Group => "jira-employee-notifications";

    protected override async Task ProcessAsync(IssueAuditEvent e, CancellationToken ct)
    {
        if (e.EntityType != "EMPLOYEE") return;
        if (e.EventType is not ("ABSENCE_REQUESTED" or "ABSENCE_APPROVED" or "ABSENCE_REJECTED" or "ABSENCE_CANCELLED")) return;

        await using var scope = scopes.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<JiraDbContext>();

        using var doc = JsonDocument.Parse(e.NewValues ?? "{}");
        var root = doc.RootElement;

        long recipientUserId = 0;
        string? reason = null;

        if (e.EventType is "ABSENCE_APPROVED" or "ABSENCE_REJECTED")
        {
            if (root.TryGetProperty("employeeUserId", out var empUserProp))
                recipientUserId = empUserProp.GetInt64();

            var status = e.EventType == "ABSENCE_APPROVED" ? "approved" : "rejected";
            var days = root.TryGetProperty("days", out var daysProp) ? daysProp.GetInt32() : 1;
            var kind = root.TryGetProperty("kind", out var kindProp) ? kindProp.GetString() : "Leave";
            var note = root.TryGetProperty("decisionNote", out var noteProp) ? noteProp.GetString() : null;
            reason = $"Your {days}-day {kind} request was {status}." + (string.IsNullOrWhiteSpace(note) ? "" : $" Note: {note}");
        }
        else if (e.EventType == "ABSENCE_REQUESTED")
        {
            if (root.TryGetProperty("managerUserId", out var mgrProp) && mgrProp.GetInt64() > 0)
                recipientUserId = mgrProp.GetInt64();

            var empName = root.TryGetProperty("employeeName", out var nameProp) ? nameProp.GetString() : "An employee";
            var days = root.TryGetProperty("days", out var daysProp) ? daysProp.GetInt32() : 1;
            var kind = root.TryGetProperty("kind", out var kindProp) ? kindProp.GetString() : "Leave";
            reason = $"{empName} requested {days} day(s) {kind} leave.";
        }

        if (recipientUserId <= 0 || recipientUserId == e.PerformedByUserId) return;

        var id = Guid.NewGuid();
        await db.Database.ExecuteSqlInterpolatedAsync($"""
            INSERT INTO notifications (id, event_id, tenant_id, recipient_user_id, actor_user_id, issue_id, kind, reason, created_at)
            VALUES ({id}, {e.EventId}, {e.TenantId}, {recipientUserId}, {e.PerformedByUserId}, 0, {e.EventType}, {reason}, {e.OccurredAt})
            ON CONFLICT (tenant_id, event_id, recipient_user_id) DO NOTHING
            """, ct);
    }
}
