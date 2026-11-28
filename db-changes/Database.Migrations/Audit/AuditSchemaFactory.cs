using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Pgvector.EntityFrameworkCore;

namespace AIWorkHub.Database.Migrations.Audit;

public sealed class AuditSchemaFactory : IDesignTimeDbContextFactory<AuditSchemaContext>
{
    public AuditSchemaContext CreateDbContext(string[] args) => new(
        new DbContextOptionsBuilder<AuditSchemaContext>()
            .UseNpgsql(Environment.GetEnvironmentVariable("AIWORKHUB_MIGRATION_CONNECTION")
                ?? "Host=localhost;Database=audit_design_only;Username=aiworkhub", options =>
                {
                    options.MigrationsHistoryTable("__SchemaMigrationsHistory");
                    
                })
            .Options);
}
