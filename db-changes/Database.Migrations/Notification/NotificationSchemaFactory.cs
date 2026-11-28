using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Pgvector.EntityFrameworkCore;

namespace AIWorkHub.Database.Migrations.NotificationStore;

public sealed class NotificationSchemaFactory : IDesignTimeDbContextFactory<NotificationSchemaContext>
{
    public NotificationSchemaContext CreateDbContext(string[] args) => new(
        new DbContextOptionsBuilder<NotificationSchemaContext>()
            .UseNpgsql(Environment.GetEnvironmentVariable("AIWORKHUB_MIGRATION_CONNECTION")
                ?? "Host=localhost;Database=notification_design_only;Username=aiworkhub", options =>
                {
                    options.MigrationsHistoryTable("__SchemaMigrationsHistory");
                    
                })
            .Options);
}
