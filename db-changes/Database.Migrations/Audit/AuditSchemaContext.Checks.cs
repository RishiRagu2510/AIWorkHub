using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace AIWorkHub.Database.Migrations.Audit;

public partial class AuditSchemaContext
{
    partial void OnModelCreatingPartial(ModelBuilder modelBuilder)
    {
        // Reverse engineering omits CLR-default SQL defaults; retain all database defaults.
        AddDefault(modelBuilder, "ai_action_logs", "occurred_at", "CURRENT_TIMESTAMP");
        AddDefault(modelBuilder, "audit_logs", "metadata", "'{}'::jsonb");
        AddDefault(modelBuilder, "audit_logs", "occurred_at", "CURRENT_TIMESTAMP");
        AddDefault(modelBuilder, "data_access_logs", "metadata", "'{}'::jsonb");
        AddDefault(modelBuilder, "data_access_logs", "occurred_at", "CURRENT_TIMESTAMP");
        AddDefault(modelBuilder, "security_events", "metadata", "'{}'::jsonb");
        AddDefault(modelBuilder, "security_events", "occurred_at", "CURRENT_TIMESTAMP");
        AddDefault(modelBuilder, "security_events", "severity", "'INFO'::character varying");

        AddCheck(modelBuilder, "ai_action_logs", "ck_ai_action_logs_status", "action_status IN ('REQUESTED', 'ALLOWED', 'DENIED', 'APPROVAL_REQUIRED', 'APPROVED', 'EXECUTED', 'FAILED')");
        AddCheck(modelBuilder, "data_access_logs", "ck_data_access_logs_result", "access_result IN ('ALLOWED', 'DENIED')");
        AddCheck(modelBuilder, "security_events", "ck_security_events_severity", "severity IN ('INFO', 'WARNING', 'HIGH', 'CRITICAL')");
    }

    private static void AddCheck(ModelBuilder builder, string table, string name, string expression)
    {
        var entity = builder.Model.GetEntityTypes().Single(e => e.GetTableName() == table);
        builder.Entity(entity.Name).ToTable(table, t => t.HasCheckConstraint(name, expression));
    }
    private static void AddDefault(ModelBuilder builder, string table, string column, string expression)
    {
        var entity = builder.Model.GetEntityTypes().Single(e => e.GetTableName() == table);
        var property = entity.GetProperties().Single(p => p.GetColumnName(StoreObjectIdentifier.Table(table, null)) == column);
        property.SetDefaultValue(null);
        property.SetDefaultValueSql(expression);
    }

}
