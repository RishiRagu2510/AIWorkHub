using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace AIWorkHub.Database.Migrations.NotificationStore;

public partial class NotificationSchemaContext
{
    partial void OnModelCreatingPartial(ModelBuilder modelBuilder)
    {
        // Keep UNIQUE constraints as named alternate keys, not standalone indexes.
        AddUniqueConstraint(modelBuilder, "notification_preferences", "uq_notification_preferences", ["tenant_id", "user_id", "notification_type", "channel"]);
        AddUniqueConstraint(modelBuilder, "notification_templates", "uq_notification_templates", ["tenant_id", "code", "channel"]);

        // Reverse engineering omits CLR-default SQL defaults; retain all database defaults.
        AddDefault(modelBuilder, "notification_deliveries", "created_at", "CURRENT_TIMESTAMP");
        AddDefault(modelBuilder, "notification_deliveries", "retry_count", "0");
        AddDefault(modelBuilder, "notification_deliveries", "status", "'QUEUED'::character varying");
        AddDefault(modelBuilder, "notification_preferences", "created_at", "CURRENT_TIMESTAMP");
        AddDefault(modelBuilder, "notification_preferences", "enabled", "true");
        AddDefault(modelBuilder, "notification_preferences", "updated_at", "CURRENT_TIMESTAMP");
        AddDefault(modelBuilder, "notification_templates", "active", "true");
        AddDefault(modelBuilder, "notification_templates", "created_at", "CURRENT_TIMESTAMP");
        AddDefault(modelBuilder, "notification_templates", "updated_at", "CURRENT_TIMESTAMP");
        AddDefault(modelBuilder, "notifications", "channel", "'IN_APP'::character varying");
        AddDefault(modelBuilder, "notifications", "created_at", "CURRENT_TIMESTAMP");

        AddCheck(modelBuilder, "notification_deliveries", "ck_notification_deliveries_channel", "channel IN ('IN_APP', 'EMAIL', 'WEBHOOK')");
        AddCheck(modelBuilder, "notification_deliveries", "ck_notification_deliveries_retry", "(retry_count >= 0)");
        AddCheck(modelBuilder, "notification_deliveries", "ck_notification_deliveries_status", "status IN ('QUEUED', 'SENT', 'FAILED', 'CANCELLED')");
        AddCheck(modelBuilder, "notification_templates", "ck_notification_templates_channel", "channel IN ('IN_APP', 'EMAIL', 'WEBHOOK')");
        AddCheck(modelBuilder, "notifications", "ck_notifications_channel", "channel IN ('IN_APP', 'EMAIL', 'WEBHOOK')");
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

    private static void AddUniqueConstraint(ModelBuilder builder, string table, string name, string[] columns)
    {
        var entity = builder.Model.GetEntityTypes().Single(e => e.GetTableName() == table);
        var store = StoreObjectIdentifier.Table(table, null);
        var properties = columns.Select(column => entity.GetProperties().Single(p => p.GetColumnName(store) == column).Name).ToArray();
        var index = entity.GetIndexes().SingleOrDefault(i => i.GetDatabaseName() == name);
        if (index is not null) entity.RemoveIndex(index);
        builder.Entity(entity.Name).HasAlternateKey(properties).HasName(name);
    }

}
