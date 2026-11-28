using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Pgvector.EntityFrameworkCore;

namespace AIWorkHub.Database.Migrations.Identity;

public sealed class IdentitySchemaFactory : IDesignTimeDbContextFactory<IdentitySchemaContext>
{
    public IdentitySchemaContext CreateDbContext(string[] args) => new(
        new DbContextOptionsBuilder<IdentitySchemaContext>()
            .UseNpgsql(Environment.GetEnvironmentVariable("AIWORKHUB_MIGRATION_CONNECTION")
                ?? "Host=localhost;Database=identity_design_only;Username=aiworkhub", options =>
                {
                    options.MigrationsHistoryTable("__SchemaMigrationsHistory");
                    
                })
            .Options);
}
