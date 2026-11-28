using AIWorkHub.Database.Migrations.Audit;
using AIWorkHub.Database.Migrations.Identity;
using AIWorkHub.Database.Migrations.Jira;
using AIWorkHub.Database.Migrations.Knowledge;
using AIWorkHub.Database.Migrations.NotificationStore;
using AIWorkHub.Database.Migrations.Schema;
using AIWorkHub.Database.Migrations.Seeding;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql;

if (args.Length < 2 || args[0] is not ("migrate" or "verify" or "seed-demo"))
{
    Console.Error.WriteLine("Usage: Database.Migrations <migrate|verify|seed-demo> <identity|jira|audit|knowledge|notification> [--adopt-existing]\n" +
        "Set AIWORKHUB_MIGRATION_CONNECTION. seed-demo also requires DOTNET_ENVIRONMENT=Development.");
    return 2;
}

try
{
    if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("AIWORKHUB_MIGRATION_CONNECTION")))
        throw new InvalidOperationException("AIWORKHUB_MIGRATION_CONNECTION is required; no default application database is used.");
    if (args.Skip(2).Any(a => a != "--adopt-existing")) throw new ArgumentException("Unknown option.");
    var service = args[1].ToLowerInvariant();
    await using DbContext db = service switch
    {
        "identity" => new IdentitySchemaFactory().CreateDbContext([]),
        "jira" => new JiraSchemaFactory().CreateDbContext([]),
        "audit" => new AuditSchemaFactory().CreateDbContext([]),
        "knowledge" => new KnowledgeSchemaFactory().CreateDbContext([]),
        "notification" => new NotificationSchemaFactory().CreateDbContext([]),
        _ => throw new ArgumentException("Unknown database owner: " + service)
    };
    if (args[0] == "seed-demo" && (service != "identity" || Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT") != "Development"))
        throw new InvalidOperationException("Demo seeding is only available for identity with DOTNET_ENVIRONMENT=Development.");
    if (db.Database.HasPendingModelChanges())
        throw new InvalidOperationException("The schema model has uncommitted changes. Generate and review a migration first.");
    await db.Database.OpenConnectionAsync();
    var connection = (NpgsqlConnection)db.Database.GetDbConnection();
    // One deployment/seed process per database. Session lock is released when the connection closes.
    await using (var command = new NpgsqlCommand("SELECT pg_advisory_lock(1095321416, 1)", connection))
        await command.ExecuteNonQueryAsync();

    try
    {
    if (args[0] == "verify")
    {
        await SchemaContract.VerifyBaselineAsync(service, connection);
        Console.WriteLine($"{service}: baseline schema contract verified.");
        return 0;
    }
    if (args[0] == "migrate")
    {
        var applied = (await db.Database.GetAppliedMigrationsAsync()).ToArray();
        var actual = await SchemaContract.ReadAsync(connection);
        if (applied.Length == 0 && actual.Any(e => e.StartsWith("table|", StringComparison.Ordinal)))
        {
            if (!args.Contains("--adopt-existing"))
                throw new InvalidOperationException("Existing schema detected. Use --adopt-existing to validate and adopt it without recreating tables.");
            await SchemaContract.VerifyBaselineAsync(service, connection);
            // Separate history prevents replaying the historical IdentityTenant SQL migrations.
            var history = db.GetService<IHistoryRepository>();
            var initial = db.Database.GetMigrations().First();
            await using var transaction = await db.Database.BeginTransactionAsync();
            await BaselineAdoption.AddModelObjectsAsync(db, initial);
            await db.Database.ExecuteSqlRawAsync(history.GetCreateIfNotExistsScript());
            await db.Database.ExecuteSqlRawAsync(history.GetInsertScript(new HistoryRow(initial, ProductInfo.GetVersion())));
            await transaction.CommitAsync();
            Console.WriteLine($"{service}: existing baseline adopted; application rows preserved.");
        }
        await db.Database.MigrateAsync();
        if (db is IdentitySchemaContext identity) await IdentitySeeder.SeedReferenceDataAsync(identity);
        Console.WriteLine($"{service}: migrations and reference data applied.");
    }
    else
    {
        if (!(await db.Database.GetAppliedMigrationsAsync()).Any())
            throw new InvalidOperationException("Apply schema migrations before seeding demo data.");
        await IdentitySeeder.SeedDemoAsync((IdentitySchemaContext)db);
        Console.WriteLine("identity: development demo tenant and roles seeded.");
    }
    return 0;
    }
    finally
    {
        await using var unlock = new NpgsqlCommand("SELECT pg_advisory_unlock(1095321416, 1)", connection);
        await unlock.ExecuteNonQueryAsync();
    }
}
catch (Exception exception)
{
    // Never print connection strings or command-line arguments containing credentials.
    Console.Error.WriteLine(exception.Message);
    return 1;
}
