using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Npgsql;

namespace AIAgent.Api.Controllers;

[ApiController]
[Route("api/ai/usage")]
[Authorize]
public sealed class AiUsageController(IConfiguration configuration) : ControllerBase
{
    private readonly string? _connStr = configuration.GetConnectionString("DefaultConnection")
        ?? configuration.GetConnectionString("Postgres");

    [HttpGet]
    public async Task<IActionResult> GetUsage(CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(_connStr))
            return Ok(new { totalRequests = 0, byTenant = Array.Empty<object>(), bySource = Array.Empty<object>() });

        try
        {
            await using var conn = new NpgsqlConnection(_connStr);
            await conn.OpenAsync(ct);

            await using var ensureCmd = new NpgsqlCommand(
                @"CREATE TABLE IF NOT EXISTS public.ai_usage_logs (
                    id BIGSERIAL PRIMARY KEY,
                    tenant_id BIGINT NOT NULL DEFAULT 0,
                    model TEXT NOT NULL,
                    source TEXT NOT NULL DEFAULT 'AIWorkHub',
                    created_at TIMESTAMPTZ NOT NULL DEFAULT NOW()
                );",
                conn);
            await ensureCmd.ExecuteNonQueryAsync(ct);

            var byTenant = new List<object>();
            await using (var cmd = new NpgsqlCommand(
                @"SELECT u.tenant_id, COALESCE(t.""Name"", 'Tenant #' || u.tenant_id) AS tenant_name,
                         COUNT(*)::int AS requests, MAX(u.created_at) AS last_used_at
                  FROM public.ai_usage_logs u
                  LEFT JOIN identity.""Tenants"" t ON t.""Id"" = u.tenant_id
                  GROUP BY u.tenant_id, t.""Name""
                  ORDER BY requests DESC;",
                conn))
            await using (var reader = await cmd.ExecuteReaderAsync(ct))
            {
                while (await reader.ReadAsync(ct))
                {
                    byTenant.Add(new
                    {
                        tenantId = reader.GetInt64(0),
                        tenantName = reader.GetString(1),
                        requests = reader.GetInt32(2),
                        lastUsedAt = reader.GetDateTime(3)
                    });
                }
            }

            var bySource = new List<object>();
            await using (var cmd = new NpgsqlCommand(
                @"SELECT source, model, COUNT(*)::int AS requests, MAX(created_at) AS last_used_at
                  FROM public.ai_usage_logs
                  GROUP BY source, model
                  ORDER BY requests DESC;",
                conn))
            await using (var reader = await cmd.ExecuteReaderAsync(ct))
            {
                while (await reader.ReadAsync(ct))
                {
                    bySource.Add(new
                    {
                        source = reader.GetString(0),
                        model = reader.GetString(1),
                        requests = reader.GetInt32(2),
                        lastUsedAt = reader.GetDateTime(3)
                    });
                }
            }

            var totalRequests = bySource.Sum(x => ((dynamic)x).requests);
            return Ok(new { totalRequests, byTenant, bySource });
        }
        catch
        {
            return Ok(new { totalRequests = 0, byTenant = Array.Empty<object>(), bySource = Array.Empty<object>() });
        }
    }
}
