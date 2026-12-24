using IdentityTenant.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TenantContext;

namespace IdentityTenant.Api.Controllers;

public sealed record TenantBrandingDto(string? LogoUrl, string PortalTheme, string? PrimaryColor);
public sealed record TenantBrandingInput(string? LogoUrl, string? PortalTheme, string? PrimaryColor);
public sealed record TenantAiKeyDto(string Provider, bool HasCustomKey, string? MaskedKey);
public sealed record TenantAiKeyInput(string? Provider, string ApiKey);
public sealed record TenantSsoDto(bool Enabled, string Provider, string? IssuerUrl, string? ClientId, bool HasClientSecret);
public sealed record TenantSsoInput(bool Enabled, string? Provider, string? IssuerUrl, string? ClientId, string? ClientSecret);
public sealed record EnsureUserInput(string Email, string? DisplayName);

[ApiController]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
public sealed class TenantSettingsController(IdentityTenantDbContext db, ITenantContext actor) : ControllerBase
{
    private async Task EnsureTableAsync(CancellationToken ct)
    {
        await db.Database.ExecuteSqlRawAsync(
            """
            CREATE TABLE IF NOT EXISTS tenant_settings (
                tenant_id BIGINT PRIMARY KEY,
                logo_url TEXT,
                portal_theme VARCHAR(32) NOT NULL DEFAULT 'default',
                primary_color VARCHAR(20),
                ai_provider VARCHAR(32) NOT NULL DEFAULT 'gemini',
                ai_api_key TEXT,
                sso_enabled BOOLEAN NOT NULL DEFAULT FALSE,
                sso_provider VARCHAR(32) NOT NULL DEFAULT 'oidc',
                sso_issuer_url TEXT,
                sso_client_id TEXT,
                sso_client_secret TEXT,
                updated_at TIMESTAMPTZ NOT NULL DEFAULT NOW()
            );
            """, ct);
    }

    [HttpGet("api/tenant/branding")]
    public async Task<IActionResult> GetBranding(CancellationToken ct)
    {
        await EnsureTableAsync(ct);
        var row = await db.Database
            .SqlQuery<TenantBrandingDto>(
                $"""
                SELECT logo_url AS "LogoUrl", portal_theme AS "PortalTheme", primary_color AS "PrimaryColor"
                FROM tenant_settings
                WHERE tenant_id = {actor.TenantId}
                """)
            .FirstOrDefaultAsync(ct);
        return Ok(row ?? new TenantBrandingDto(null, "default", null));
    }

    [HttpPut("api/platform/tenants/{tenantId:long}/branding")]
    [Authorize(Roles = "OWNER,ADMIN")]
    public async Task<IActionResult> UpdateBranding(long tenantId, TenantBrandingInput input, CancellationToken ct)
    {
        await EnsureTableAsync(ct);
        var theme = string.IsNullOrWhiteSpace(input.PortalTheme) ? "default" : input.PortalTheme.Trim().ToLowerInvariant();
        var row = await db.Database
            .SqlQuery<TenantBrandingDto>(
                $"""
                INSERT INTO tenant_settings (tenant_id, logo_url, portal_theme, primary_color, updated_at)
                VALUES ({tenantId}, {input.LogoUrl}, {theme}, {input.PrimaryColor}, NOW())
                ON CONFLICT (tenant_id) DO UPDATE
                SET logo_url = EXCLUDED.logo_url,
                    portal_theme = EXCLUDED.portal_theme,
                    primary_color = EXCLUDED.primary_color,
                    updated_at = NOW()
                RETURNING logo_url AS "LogoUrl", portal_theme AS "PortalTheme", primary_color AS "PrimaryColor"
                """)
            .FirstAsync(ct);
        return Ok(row);
    }

    [HttpGet("api/tenant/ai-key")]
    [Authorize(Roles = "OWNER,ADMIN")]
    public async Task<IActionResult> GetAiKey(CancellationToken ct)
    {
        await EnsureTableAsync(ct);
        var row = await db.Database
            .SqlQuery<AiKeyRow>(
                $"""
                SELECT ai_provider AS "Provider", ai_api_key AS "ApiKey"
                FROM tenant_settings
                WHERE tenant_id = {actor.TenantId}
                """)
            .FirstOrDefaultAsync(ct);

        if (row is null || string.IsNullOrWhiteSpace(row.ApiKey))
            return Ok(new TenantAiKeyDto("gemini", false, null));

        var masked = row.ApiKey.Length <= 8
            ? "****"
            : $"{row.ApiKey[..4]}...{row.ApiKey[^4..]}";
        return Ok(new TenantAiKeyDto(row.Provider, true, masked));
    }

    [HttpPut("api/tenant/ai-key")]
    [Authorize(Roles = "OWNER,ADMIN")]
    public async Task<IActionResult> SetAiKey(TenantAiKeyInput input, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(input.ApiKey))
            return BadRequest(new { error = "API key is required." });

        await EnsureTableAsync(ct);
        var provider = string.IsNullOrWhiteSpace(input.Provider) ? "gemini" : input.Provider.Trim().ToLowerInvariant();
        await db.Database.ExecuteSqlInterpolatedAsync(
            $"""
            INSERT INTO tenant_settings (tenant_id, ai_provider, ai_api_key, updated_at)
            VALUES ({actor.TenantId}, {provider}, {input.ApiKey.Trim()}, NOW())
            ON CONFLICT (tenant_id) DO UPDATE
            SET ai_provider = EXCLUDED.ai_provider,
                ai_api_key = EXCLUDED.ai_api_key,
                updated_at = NOW();
            """, ct);

        return await GetAiKey(ct);
    }

    [HttpGet("api/tenant/sso")]
    [Authorize(Roles = "OWNER,ADMIN")]
    public async Task<IActionResult> GetSso(CancellationToken ct)
    {
        await EnsureTableAsync(ct);
        var row = await db.Database
            .SqlQuery<SsoRow>(
                $"""
                SELECT sso_enabled AS "Enabled", sso_provider AS "Provider",
                       sso_issuer_url AS "IssuerUrl", sso_client_id AS "ClientId",
                       sso_client_secret AS "ClientSecret"
                FROM tenant_settings
                WHERE tenant_id = {actor.TenantId}
                """)
            .FirstOrDefaultAsync(ct);

        return row is null
            ? Ok(new TenantSsoDto(false, "oidc", null, null, false))
            : Ok(new TenantSsoDto(row.Enabled, row.Provider, row.IssuerUrl, row.ClientId, !string.IsNullOrWhiteSpace(row.ClientSecret)));
    }

    [HttpPut("api/tenant/sso")]
    [Authorize(Roles = "OWNER,ADMIN")]
    public async Task<IActionResult> SetSso(TenantSsoInput input, CancellationToken ct)
    {
        await EnsureTableAsync(ct);
        var provider = string.IsNullOrWhiteSpace(input.Provider) ? "oidc" : input.Provider.Trim().ToLowerInvariant();
        await db.Database.ExecuteSqlInterpolatedAsync(
            $"""
            INSERT INTO tenant_settings (tenant_id, sso_enabled, sso_provider, sso_issuer_url, sso_client_id, sso_client_secret, updated_at)
            VALUES ({actor.TenantId}, {input.Enabled}, {provider}, {input.IssuerUrl}, {input.ClientId}, {input.ClientSecret}, NOW())
            ON CONFLICT (tenant_id) DO UPDATE
            SET sso_enabled = EXCLUDED.sso_enabled,
                sso_provider = EXCLUDED.sso_provider,
                sso_issuer_url = EXCLUDED.sso_issuer_url,
                sso_client_id = EXCLUDED.sso_client_id,
                sso_client_secret = COALESCE(EXCLUDED.sso_client_secret, tenant_settings.sso_client_secret),
                updated_at = NOW();
            """, ct);
        return await GetSso(ct);
    }

    [HttpPost("api/users/ensure")]
    [Authorize(Roles = "OWNER,ADMIN,HR,HUMAN_RESOURCE")]
    public async Task<IActionResult> EnsureUser(EnsureUserInput input, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(input.Email))
            return BadRequest(new { error = "Email is required." });

        var email = input.Email.Trim().ToLowerInvariant();
        var displayName = string.IsNullOrWhiteSpace(input.DisplayName) ? email : input.DisplayName.Trim();

        var existing = await db.Users
            .AsNoTracking()
            .Where(u => u.TenantId == actor.TenantId && u.Email == email)
            .Select(u => new { u.Id, u.Email, u.DisplayName })
            .FirstOrDefaultAsync(ct);

        if (existing is not null)
            return Ok(new { id = existing.Id, email = existing.Email, displayName = existing.DisplayName });

        var user = new IdentityTenant.Domain.Entities.User(actor.TenantId, email, displayName);
        db.Users.Add(user);
        await db.SaveChangesAsync(ct);

        return Ok(new { id = user.Id, email = user.Email, displayName = user.DisplayName });
    }

    private sealed class SsoRow
    {
        public bool Enabled { get; set; }
        public string Provider { get; set; } = "oidc";
        public string? IssuerUrl { get; set; }
        public string? ClientId { get; set; }
        public string? ClientSecret { get; set; }
    }

    private sealed class AiKeyRow
    {
        public string Provider { get; set; } = "gemini";
        public string? ApiKey { get; set; }
    }
}
