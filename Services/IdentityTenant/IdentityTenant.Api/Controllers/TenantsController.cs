using Authorization;
using IdentityTenant.Application.DTOs;
using IdentityTenant.Application.Services;
using IdentityTenant.Domain.Entities;
using IdentityTenant.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TenantContext;

namespace IdentityTenant.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class TenantsController : ControllerBase
{
    private readonly IdentityTenantDbContext _db;
    private readonly ITenantContext _tenantContext;
    private readonly TenantService _tenantService;

    public TenantsController(
        TenantService tenantService,
        ITenantContext tenantContext,
        IdentityTenantDbContext db)
    {
        _tenantService = tenantService;
        _tenantContext = tenantContext;
        _db = db;
    }

    [HttpGet("theme")]
    public async Task<IActionResult> GetTheme(CancellationToken cancellationToken)
    {
        if (!_tenantContext.IsAuthenticated) return Unauthorized();

        var settings = await _db.TenantSettings.AsNoTracking()
            .FirstOrDefaultAsync(s => s.TenantId == _tenantContext.TenantId, cancellationToken);

        var theme = "light";
        if (settings?.Settings != null &&
            settings.Settings.TryGetValue("theme", out var themeObj) &&
            themeObj is not null)
        {
            var raw = themeObj.ToString()?.Trim().ToLowerInvariant();
            if (raw == "dark") theme = "dark";
        }

        string? logoUrl = null;
        if (settings?.Settings != null &&
            settings.Settings.TryGetValue("logoUrl", out var logoObj) &&
            logoObj is not null)
        {
            var rawLogo = logoObj.ToString()?.Trim();
            if (!string.IsNullOrEmpty(rawLogo)) logoUrl = rawLogo;
        }

        return Ok(new { theme, logoUrl });
    }

    [HttpPut("theme")]
    public async Task<IActionResult> UpdateTheme(
        [FromBody] ThemeUpdateRequest request,
        CancellationToken cancellationToken)
    {
        if (!_tenantContext.IsAuthenticated) return Unauthorized();

        if (!_tenantContext.Roles.Any(r => string.Equals(r, "ADMIN", StringComparison.OrdinalIgnoreCase)))
            return Forbid();

        var desired = request?.Theme?.Trim().ToLowerInvariant() == "dark" ? "dark" : "light";

        var settings = await _db.TenantSettings
            .FirstOrDefaultAsync(s => s.TenantId == _tenantContext.TenantId, cancellationToken);

        if (settings is null)
        {
            settings = new TenantSettings(_tenantContext.TenantId);
            settings.Update(settings.Timezone, settings.Locale,
                new Dictionary<string, object?> { ["theme"] = desired });
            _db.TenantSettings.Add(settings);
        }
        else
        {
            var dict = new Dictionary<string, object?>(settings.Settings)
            {
                ["theme"] = desired
            };
            settings.Update(settings.Timezone, settings.Locale, dict);
        }

        await _db.SaveChangesAsync(cancellationToken);
        return Ok(new { theme = desired });
    }

    [RequirePermission("TENANT_VIEW")]
    [HttpGet("{tenantId:long}")]
    public async Task<ActionResult<TenantDto>> GetById(
        long tenantId,
        CancellationToken cancellationToken)
    {
        if (!_tenantContext.IsAuthenticated) return Unauthorized();

        if (tenantId != _tenantContext.TenantId) return Forbid();

        var tenant = await _tenantService.GetByIdAsync(
            tenantId,
            cancellationToken);

        if (tenant is null) return NotFound();

        return Ok(tenant);
    }

    [RequirePermission("TENANT_VIEW")]
    [HttpGet("me")]
    public async Task<ActionResult<TenantDto>> GetCurrentTenant(
        CancellationToken cancellationToken)
    {
        if (!_tenantContext.IsAuthenticated) return Unauthorized();

        var tenant = await _tenantService.GetByIdAsync(
            _tenantContext.TenantId,
            cancellationToken);

        if (tenant is null) return NotFound();

        return Ok(tenant);
    }

    [HttpPut("branding")]
    public async Task<IActionResult> UpdateBranding(
        [FromBody] BrandingUpdateRequest request,
        CancellationToken cancellationToken)
    {
        if (!_tenantContext.IsAuthenticated) return Unauthorized();

        if (!_tenantContext.Roles.Any(r => string.Equals(r, "ADMIN", StringComparison.OrdinalIgnoreCase)))
            return Forbid();

        var logoUrl = string.IsNullOrWhiteSpace(request?.LogoUrl) ? null : request.LogoUrl.Trim();

        var settings = await _db.TenantSettings
            .FirstOrDefaultAsync(s => s.TenantId == _tenantContext.TenantId, cancellationToken);

        if (settings is null)
        {
            settings = new TenantSettings(_tenantContext.TenantId);
            settings.Update(settings.Timezone, settings.Locale,
                new Dictionary<string, object?> { ["logoUrl"] = logoUrl });
            _db.TenantSettings.Add(settings);
        }
        else
        {
            var dict = new Dictionary<string, object?>(settings.Settings)
            {
                ["logoUrl"] = logoUrl
            };
            settings.Update(settings.Timezone, settings.Locale, dict);
        }

        await _db.SaveChangesAsync(cancellationToken);

        return Ok(new { logoUrl });
    }

    [HttpGet("ai-key")]
    public async Task<IActionResult> GetAiKey(CancellationToken cancellationToken)
    {
        if (!_tenantContext.IsAuthenticated) return Unauthorized();

        var settings = await _db.TenantSettings.AsNoTracking()
            .FirstOrDefaultAsync(s => s.TenantId == _tenantContext.TenantId, cancellationToken);

        string? rawKey = null;
        if (settings?.Settings != null &&
            settings.Settings.TryGetValue("aiApiKey", out var keyObj) &&
            keyObj is not null)
        {
            rawKey = keyObj.ToString()?.Trim();
        }

        var configured = !string.IsNullOrEmpty(rawKey);
        var maskedKey = configured && rawKey!.Length > 8
            ? $"{rawKey[..4]}••••{rawKey[^4..]}"
            : configured ? "••••••••" : null;

        return Ok(new { configured, maskedKey });
    }

    [HttpPut("ai-key")]
    public async Task<IActionResult> UpdateAiKey(
        [FromBody] AiKeyUpdateRequest request,
        CancellationToken cancellationToken)
    {
        if (!_tenantContext.IsAuthenticated) return Unauthorized();

        if (!_tenantContext.Roles.Any(r => string.Equals(r, "ADMIN", StringComparison.OrdinalIgnoreCase)))
            return Forbid();

        var aiApiKey = string.IsNullOrWhiteSpace(request?.AiApiKey) ? null : request.AiApiKey.Trim();

        var settings = await _db.TenantSettings
            .FirstOrDefaultAsync(s => s.TenantId == _tenantContext.TenantId, cancellationToken);

        if (settings is null)
        {
            settings = new TenantSettings(_tenantContext.TenantId);
            settings.Update(settings.Timezone, settings.Locale,
                new Dictionary<string, object?> { ["aiApiKey"] = aiApiKey });
            _db.TenantSettings.Add(settings);
        }
        else
        {
            var dict = new Dictionary<string, object?>(settings.Settings)
            {
                ["aiApiKey"] = aiApiKey
            };
            settings.Update(settings.Timezone, settings.Locale, dict);
        }

        await _db.SaveChangesAsync(cancellationToken);

        return Ok(new { configured = !string.IsNullOrEmpty(aiApiKey) });
    }

    [HttpGet("announcements")]
    public async Task<IActionResult> GetAnnouncements(CancellationToken cancellationToken)
    {
        if (!_tenantContext.IsAuthenticated) return Unauthorized();
        var connStr = _db.Database.GetConnectionString();
        if (string.IsNullOrWhiteSpace(connStr)) return Ok(Array.Empty<object>());

        await using var conn = new Npgsql.NpgsqlConnection(connStr);
        await conn.OpenAsync(cancellationToken);
        await using var ensureCmd = new Npgsql.NpgsqlCommand(
            @"CREATE TABLE IF NOT EXISTS public.tenant_announcements (
                id BIGSERIAL PRIMARY KEY,
                tenant_id BIGINT NOT NULL,
                title TEXT NOT NULL,
                category TEXT NOT NULL DEFAULT 'Announcement',
                body TEXT NOT NULL,
                author TEXT NOT NULL,
                created_at TIMESTAMPTZ NOT NULL DEFAULT NOW()
            );", conn);
        await ensureCmd.ExecuteNonQueryAsync(cancellationToken);

        var items = new List<object>();
        await using var cmd = new Npgsql.NpgsqlCommand(
            @"SELECT id, title, category, body, author, created_at
              FROM public.tenant_announcements
              WHERE tenant_id = @tid
              ORDER BY created_at DESC;", conn);
        cmd.Parameters.AddWithValue("tid", _tenantContext.TenantId);
        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            items.Add(new
            {
                id = reader.GetInt64(0),
                title = reader.GetString(1),
                category = reader.GetString(2),
                body = reader.GetString(3),
                author = reader.GetString(4),
                createdAt = reader.GetDateTime(5)
            });
        }
        return Ok(items);
    }

    [HttpPost("announcements")]
    public async Task<IActionResult> CreateAnnouncement(
        [FromBody] AnnouncementCreateRequest request,
        CancellationToken cancellationToken)
    {
        if (!_tenantContext.IsAuthenticated) return Unauthorized();
        if (string.IsNullOrWhiteSpace(request?.Title) || string.IsNullOrWhiteSpace(request?.Body))
            return BadRequest("Title and body are required.");

        var connStr = _db.Database.GetConnectionString();
        await using var conn = new Npgsql.NpgsqlConnection(connStr);
        await conn.OpenAsync(cancellationToken);
        await using var ensureCmd = new Npgsql.NpgsqlCommand(
            @"CREATE TABLE IF NOT EXISTS public.tenant_announcements (
                id BIGSERIAL PRIMARY KEY,
                tenant_id BIGINT NOT NULL,
                title TEXT NOT NULL,
                category TEXT NOT NULL DEFAULT 'Announcement',
                body TEXT NOT NULL,
                author TEXT NOT NULL,
                created_at TIMESTAMPTZ NOT NULL DEFAULT NOW()
            );", conn);
        await ensureCmd.ExecuteNonQueryAsync(cancellationToken);

        var author = User.Identity?.Name ?? User.FindFirst("email")?.Value ?? "Team Member";
        await using var cmd = new Npgsql.NpgsqlCommand(
            @"INSERT INTO public.tenant_announcements (tenant_id, title, category, body, author)
              VALUES (@tid, @title, @cat, @body, @author)
              RETURNING id, created_at;", conn);
        cmd.Parameters.AddWithValue("tid", _tenantContext.TenantId);
        cmd.Parameters.AddWithValue("title", request.Title.Trim());
        cmd.Parameters.AddWithValue("cat", string.IsNullOrWhiteSpace(request.Category) ? "Announcement" : request.Category.Trim());
        cmd.Parameters.AddWithValue("body", request.Body.Trim());
        cmd.Parameters.AddWithValue("author", author);
        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
        await reader.ReadAsync(cancellationToken);
        return Ok(new
        {
            id = reader.GetInt64(0),
            title = request.Title.Trim(),
            category = string.IsNullOrWhiteSpace(request.Category) ? "Announcement" : request.Category.Trim(),
            body = request.Body.Trim(),
            author,
            createdAt = reader.GetDateTime(1)
        });
    }

    [HttpGet("timesheet-settings")]
    public async Task<IActionResult> GetTimesheetSettings(CancellationToken cancellationToken)
    {
        if (!_tenantContext.IsAuthenticated) return Unauthorized();
        var settings = await _db.TenantSettings.AsNoTracking()
            .FirstOrDefaultAsync(s => s.TenantId == _tenantContext.TenantId, cancellationToken);

        var approvalFlowEnabled = true;
        object? lockedPeriods = null;
        if (settings?.Settings != null)
        {
            if (settings.Settings.TryGetValue("approvalFlowEnabled", out var afe) && afe is not null)
                approvalFlowEnabled = !string.Equals(afe.ToString(), "false", StringComparison.OrdinalIgnoreCase);
            settings.Settings.TryGetValue("lockedPeriods", out lockedPeriods);
        }
        return Ok(new { approvalFlowEnabled, lockedPeriods = lockedPeriods ?? new Dictionary<string, bool>() });
    }

    [HttpPut("timesheet-settings")]
    public async Task<IActionResult> UpdateTimesheetSettings(
        [FromBody] TimesheetSettingsUpdateRequest request,
        CancellationToken cancellationToken)
    {
        if (!_tenantContext.IsAuthenticated) return Unauthorized();
        var settings = await _db.TenantSettings
            .FirstOrDefaultAsync(s => s.TenantId == _tenantContext.TenantId, cancellationToken);

        var dict = settings is null
            ? new Dictionary<string, object?>()
            : new Dictionary<string, object?>(settings.Settings);

        if (request?.ApprovalFlowEnabled.HasValue == true)
            dict["approvalFlowEnabled"] = request.ApprovalFlowEnabled.Value;
        if (request?.LockedPeriods is not null)
            dict["lockedPeriods"] = request.LockedPeriods;

        if (settings is null)
        {
            settings = new TenantSettings(_tenantContext.TenantId);
            settings.Update(settings.Timezone, settings.Locale, dict);
            _db.TenantSettings.Add(settings);
        }
        else
        {
            settings.Update(settings.Timezone, settings.Locale, dict);
        }

        await _db.SaveChangesAsync(cancellationToken);
        return Ok(new { ok = true });
    }

    public sealed record ThemeUpdateRequest(string? Theme);
    public sealed record BrandingUpdateRequest(string? LogoUrl);
    public sealed record AiKeyUpdateRequest(string? AiApiKey);
    public sealed record AnnouncementCreateRequest(string? Title, string? Category, string? Body);
    public sealed record TimesheetSettingsUpdateRequest(bool? ApprovalFlowEnabled, Dictionary<string, bool>? LockedPeriods);
}