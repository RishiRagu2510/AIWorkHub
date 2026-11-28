using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using Npgsql;
using Microsoft.EntityFrameworkCore.Storage;

namespace AIWorkHub.Database.Migrations.Schema;

internal static class BaselineAdoption
{
    // Reverse engineering represents referenced unique indexes as EF alternate keys and adds
    // conventional FK indexes. Install those additive objects so future migrations can address
    // the same constraint/index names on adopted and newly created databases.
    internal static async Task AddModelObjectsAsync(DbContext db, string initialMigration)
    {
        var assembly = db.GetService<IMigrationsAssembly>();
        var migration = assembly.CreateMigration(assembly.Migrations[initialMigration], db.Database.ProviderName!);
        var connection = (NpgsqlConnection)db.Database.GetDbConnection();
        var names = new HashSet<string>(StringComparer.Ordinal);
        await using (var command = new NpgsqlCommand("""
            SELECT t.relname || '|' || c.conname FROM pg_constraint c
            JOIN pg_class t ON t.oid=c.conrelid JOIN pg_namespace n ON n.oid=t.relnamespace
            WHERE n.nspname='public'
            UNION SELECT tablename || '|' || indexname FROM pg_indexes WHERE schemaname='public'
            """, connection, (NpgsqlTransaction?)db.Database.CurrentTransaction?.GetDbTransaction()))
        await using (var reader = await command.ExecuteReaderAsync())
            while (await reader.ReadAsync()) names.Add(reader.GetString(0));

        var operations = new List<MigrationOperation>();
        foreach (var table in migration.UpOperations.OfType<CreateTableOperation>())
            foreach (var key in table.UniqueConstraints)
                if (names.Add(table.Name + "|" + key.Name)) operations.Add(key);
        foreach (var index in migration.UpOperations.OfType<CreateIndexOperation>())
            if (names.Add(index.Table + "|" + index.Name)) operations.Add(index);
        foreach (var command in db.GetService<IMigrationsSqlGenerator>().Generate(operations))
            await db.Database.ExecuteSqlRawAsync(command.CommandText);
    }
}
