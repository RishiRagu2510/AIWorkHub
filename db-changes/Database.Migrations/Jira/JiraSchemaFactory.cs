using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Pgvector.EntityFrameworkCore;

namespace AIWorkHub.Database.Migrations.Jira;

public sealed class JiraSchemaFactory : IDesignTimeDbContextFactory<JiraSchemaContext>
{
    public JiraSchemaContext CreateDbContext(string[] args) => new(
        new DbContextOptionsBuilder<JiraSchemaContext>()
            .UseNpgsql(Environment.GetEnvironmentVariable("AIWORKHUB_MIGRATION_CONNECTION")
                ?? "Host=localhost;Database=jira_design_only;Username=aiworkhub", options =>
                {
                    options.MigrationsHistoryTable("__SchemaMigrationsHistory");
                    
                })
            .Options);
}
