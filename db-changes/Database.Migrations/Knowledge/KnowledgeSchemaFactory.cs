using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Pgvector.EntityFrameworkCore;

namespace AIWorkHub.Database.Migrations.Knowledge;

public sealed class KnowledgeSchemaFactory : IDesignTimeDbContextFactory<KnowledgeSchemaContext>
{
    public KnowledgeSchemaContext CreateDbContext(string[] args) => new(
        new DbContextOptionsBuilder<KnowledgeSchemaContext>()
            .UseNpgsql(Environment.GetEnvironmentVariable("AIWORKHUB_MIGRATION_CONNECTION")
                ?? "Host=localhost;Database=knowledge_design_only;Username=aiworkhub", options =>
                {
                    options.MigrationsHistoryTable("__SchemaMigrationsHistory");
                    options.UseVector();
                })
            .Options);
}
