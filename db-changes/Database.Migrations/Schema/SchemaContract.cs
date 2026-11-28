using System.Reflection;
using System.Text.Json;
using Npgsql;

namespace AIWorkHub.Database.Migrations.Schema;

internal static class SchemaContract
{
    internal static string ReadResource(string suffix)
    {
        var assembly = Assembly.GetExecutingAssembly();
        var name = assembly.GetManifestResourceNames().Single(n => n.EndsWith(suffix, StringComparison.Ordinal));
        using var reader = new StreamReader(assembly.GetManifestResourceStream(name)!);
        return reader.ReadToEnd();
    }

    internal static async Task<HashSet<string>> ReadAsync(NpgsqlConnection connection)
    {
        await using var command = new NpgsqlCommand(ReadResource("Schema.Contract.sql"), connection);
        await using var reader = await command.ExecuteReaderAsync();
        var entries = new HashSet<string>(StringComparer.Ordinal);
        while (await reader.ReadAsync()) entries.Add(reader.GetString(0));
        return entries;
    }

    internal static async Task VerifyBaselineAsync(string service, NpgsqlConnection connection)
    {
        var expected = JsonSerializer.Deserialize<string[]>(ReadResource($"Schema.{service}.json"))!;
        var actual = await ReadAsync(connection);
        var missing = expected.Where(e => !actual.Contains(e)).ToArray();
        if (missing.Length != 0)
            throw new InvalidOperationException($"{service}: schema differs from the EF baseline. No baseline was adopted. " +
                "Bring this database to the archived SQL baseline or write an explicit upgrade first. Missing/different definitions:\n" +
                string.Join("\n", missing));
    }
}
