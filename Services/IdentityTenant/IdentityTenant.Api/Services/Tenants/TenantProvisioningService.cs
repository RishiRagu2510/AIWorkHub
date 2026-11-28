using System.Net.Mail;
using System.Text.RegularExpressions;
using IdentityTenant.Application.Plans;
using IdentityTenant.Contracts;
using IdentityTenant.Domain.Entities;
using IdentityTenant.Domain.Enums;
using IdentityTenant.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace IdentityTenant.Api.Services.Tenants;

public enum TenantProvisioningOutcome
{
    Success,
    ValidationError,
    SlugAlreadyExists,
    DomainAlreadyExists,
    DatabaseError
}

public sealed record TenantProvisioningResult(
    TenantProvisioningOutcome Outcome,
    CreateTenantResponse? Response = null,
    string? Error = null,
    string? ErrorCode = null
);

public sealed partial class TenantProvisioningService(
    IdentityTenantDbContext db,
    IConfiguration configuration,
    ILogger<TenantProvisioningService> logger)
{
    private static readonly HashSet<string> CoreDeveloperPermissions = new(StringComparer.OrdinalIgnoreCase)
    {
        "USER_VIEW", "TEAM_VIEW", "PROJECT_VIEW", "ISSUE_VIEW",
        "ISSUE_CREATE", "ISSUE_UPDATE", "ISSUE_ASSIGN", "ISSUE_TRANSITION",
        "ISSUE_COMMENT_CREATE", "WORKLOG_VIEW", "WORKLOG_CREATE", "WORKLOG_UPDATE",
        "WORKLOG_DELETE", "TIMESHEET_VIEW", "EMPLOYEE_VIEW", "EMPLOYEE_UPDATE_SELF"
    };

    [GeneratedRegex("^[a-z0-9](?:[a-z0-9-]{0,98}[a-z0-9])?$", RegexOptions.Compiled)]
    private static partial Regex SlugRegex();

    public async Task<IReadOnlyList<TenantSummaryDto>> ListTenantsAsync(CancellationToken ct)
    {
        var tenants = await db.Tenants.AsNoTracking()
            .Where(t => t.Slug != "system")
            .OrderBy(t => t.Id)
            .ToListAsync(ct);

        var tenantIds = tenants.Select(t => t.Id).ToHashSet();

        var userCounts = await db.Users.AsNoTracking()
            .Where(u => tenantIds.Contains(u.TenantId))
            .GroupBy(u => u.TenantId)
            .Select(g => new { TenantId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(g => g.TenantId, g => g.Count, ct);

        var settings = await db.TenantSettings.AsNoTracking()
            .ToDictionaryAsync(s => s.TenantId, s => s.Settings, ct);

        return tenants.Select(t =>
        {
            var tenantSettings = settings.GetValueOrDefault(t.Id);
            var portals = TenantPlanSettings.ReadList(tenantSettings, TenantPlanSettings.PortalsKey);
            var features = TenantPlanSettings.ReadList(tenantSettings, TenantPlanSettings.FeaturesKey);
            var openRequests = TenantAccessRequests.StillOpen(
                TenantAccessRequests.Read(tenantSettings),
                portals,
                features);

            return new TenantSummaryDto(
                t.Id,
                t.Name,
                t.Slug,
                t.EmailDomain,
                t.Status.ToString().ToUpperInvariant(),
                userCounts.GetValueOrDefault(t.Id, 0),
                t.CreatedAt,
                portals.ToArray(),
                features.ToArray(),
                openRequests.Count
            );
        }).ToList();
    }

    public async Task<IReadOnlyList<PlatformPendingRequestDto>> ListPendingPlanRequestsAsync(CancellationToken ct)
    {
        var tenants = await db.Tenants.AsNoTracking()
            .Where(t => t.Slug != "system")
            .OrderBy(t => t.Name)
            .ToListAsync(ct);

        var settings = await db.TenantSettings.AsNoTracking()
            .ToDictionaryAsync(s => s.TenantId, s => s.Settings, ct);

        var list = new List<PlatformPendingRequestDto>();

        foreach (var tenant in tenants)
        {
            var tenantSettings = settings.GetValueOrDefault(tenant.Id);
            var portals = TenantPlanSettings.ReadList(tenantSettings, TenantPlanSettings.PortalsKey);
            var features = TenantPlanSettings.ReadList(tenantSettings, TenantPlanSettings.FeaturesKey);
            var openRequests = TenantAccessRequests.StillOpen(
                TenantAccessRequests.Read(tenantSettings),
                portals,
                features);

            foreach (var req in openRequests)
            {
                list.Add(new PlatformPendingRequestDto(
                    req.Id,
                    tenant.Id,
                    tenant.Name,
                    tenant.Slug,
                    req.Kind,
                    req.Name,
                    req.UserId,
                    req.UserName,
                    req.Note,
                    req.CreatedAt,
                    req.IsCancellation
                ));
            }
        }

        return list.OrderByDescending(r => r.CreatedAt).ToList();
    }

    public async Task<(bool Success, string? Error, string[]? Portals, string[]? Features)> UpdateTenantPlanAsync(
        long tenantId, string[] portals, string[]? features, CancellationToken ct)
    {
        var (canonicalPortals, canonicalFeatures, error) = TenantPlanSettings.Normalize(portals, features);
        if (error != null)
        {
            return (false, error, null, null);
        }

        var settings = await db.TenantSettings.FirstOrDefaultAsync(s => s.TenantId == tenantId, ct);
        if (settings == null)
        {
            if (!await db.Tenants.AnyAsync(t => t.Id == tenantId, ct))
                return (false, "Tenant not found.", null, null);

            settings = new TenantSettings(tenantId, "UTC", "en-US");
            db.TenantSettings.Add(settings);
        }

        var dict = settings.Settings is not null
            ? new Dictionary<string, object?>(settings.Settings)
            : new Dictionary<string, object?>();

        dict[TenantPlanSettings.PortalsKey] = canonicalPortals ?? [];
        dict[TenantPlanSettings.FeaturesKey] = canonicalFeatures ?? [];

        settings.Update(settings.Timezone, settings.Locale, dict);
        await db.SaveChangesAsync(ct);
        return (true, null, canonicalPortals, canonicalFeatures);
    }

    public async Task<TenantProvisioningResult> ProvisionTenantAsync(CreateTenantRequest request, CancellationToken ct)
    {
        // 1. Validation
        if (string.IsNullOrWhiteSpace(request.Name) || request.Name.Trim().Length < 2)
            return new(TenantProvisioningOutcome.ValidationError, Error: "Organization name must be at least 2 characters.", ErrorCode: "INVALID_NAME");

        var name = request.Name.Trim();
        var slug = request.Slug?.Trim().ToLowerInvariant();

        if (string.IsNullOrWhiteSpace(slug) || !SlugRegex().IsMatch(slug))
            return new(TenantProvisioningOutcome.ValidationError, Error: "Slug must be lowercase alphanumeric characters and hyphens (2-100 characters, no leading/trailing hyphens).", ErrorCode: "INVALID_SLUG");

        string? emailDomain = null;
        if (!string.IsNullOrWhiteSpace(request.EmailDomain))
        {
            emailDomain = request.EmailDomain.Trim().ToLowerInvariant();
            if (emailDomain.Length > 253 || !emailDomain.Contains('.') || Uri.CheckHostName(emailDomain) != UriHostNameType.Dns || emailDomain.EndsWith('.'))
                return new(TenantProvisioningOutcome.ValidationError, Error: "A valid company email domain is required (e.g. tcs.com).", ErrorCode: "INVALID_DOMAIN");
        }

        string? adminEmail = null;
        if (!string.IsNullOrWhiteSpace(request.AdminEmail))
        {
            adminEmail = request.AdminEmail.Trim().ToLowerInvariant();
            if (!MailAddress.TryCreate(adminEmail, out var address) || address.Address != adminEmail || adminEmail.Count(c => c == '@') != 1)
                return new(TenantProvisioningOutcome.ValidationError, Error: "A valid administrator email address is required.", ErrorCode: "INVALID_ADMIN_EMAIL");
        }

        var timezone = string.IsNullOrWhiteSpace(request.Timezone) ? "UTC" : request.Timezone.Trim();
        var locale = string.IsNullOrWhiteSpace(request.Locale) ? "en-US" : request.Locale.Trim();
        var adminName = string.IsNullOrWhiteSpace(request.AdminName) ? (adminEmail ?? "Administrator") : request.AdminName.Trim();

        // 2. Uniqueness Checks
        if (await db.Tenants.AnyAsync(t => t.Slug == slug, ct))
            return new(TenantProvisioningOutcome.SlugAlreadyExists, Error: $"The tenant slug '{slug}' is already taken.", ErrorCode: "SLUG_ALREADY_EXISTS");

        if (emailDomain != null && await db.Tenants.AnyAsync(t => t.EmailDomain != null && t.EmailDomain.ToLower() == emailDomain, ct))
            return new(TenantProvisioningOutcome.DomainAlreadyExists, Error: $"The email domain '{emailDomain}' is already registered with another organization.", ErrorCode: "DOMAIN_ALREADY_EXISTS");

        try
        {
            long tenantId;
            long? adminUserId = null;
            var createdRoles = new List<string> { "OWNER", "ADMIN", "DEVELOPER", "PROJECT_MANAGER", "USER" };

            // 3. Atomic Transaction
            await using var tx = await db.Database.BeginTransactionAsync(ct);

            // 3a. Create Tenant
            var tenant = new Tenant(name, slug, emailDomain);
            db.Tenants.Add(tenant);
            await db.SaveChangesAsync(ct);
            tenantId = tenant.Id;

            // 3b. Create TenantSettings
            var settings = new TenantSettings(tenantId, timezone, locale);
            var settingsDict = new Dictionary<string, object?>
            {
                ["theme"] = "light",
                ["environment"] = "production"
            };

            var normalizedPortals = request.Portals is { Length: > 0 } 
                ? request.Portals.Select(p => p.Trim().ToLowerInvariant()).Distinct().ToArray() 
                : new[] { "workspace", "jira" };
            var normalizedFeatures = request.Features is { Length: > 0 }
                ? request.Features.Select(f => f.Trim().ToLowerInvariant()).Distinct().ToArray()
                : Array.Empty<string>();

            settingsDict[TenantPlanSettings.PortalsKey] = normalizedPortals;
            settingsDict[TenantPlanSettings.FeaturesKey] = normalizedFeatures;
            settings.Update(timezone, locale, settingsDict);
            db.TenantSettings.Add(settings);

            // 3c. Seed Standard Tenant Roles
            var ownerRole = new Role(tenantId, "OWNER", "Owner", "Organization owner with full access to manage tenants and billing/plans");
            var adminRole = new Role(tenantId, "ADMIN", "Administrator", "Organization administration and full access");
            var devRole = new Role(tenantId, "DEVELOPER", "Developer", "Assigned project and issue access");
            var pmRole = new Role(tenantId, "PROJECT_MANAGER", "Project Manager", "Project and issue management access");
            var userRole = new Role(tenantId, "USER", "User", "Standard end-user access");

            db.Roles.AddRange(ownerRole, adminRole, devRole, pmRole, userRole);
            await db.SaveChangesAsync(ct);

            // 3d. Assign Role Permissions
            var allPermissions = await db.Permissions.AsNoTracking().ToListAsync(ct);
            foreach (var permission in allPermissions)
            {
                db.RolePermissions.Add(new RolePermission(ownerRole.Id, permission.Id));
                db.RolePermissions.Add(new RolePermission(adminRole.Id, permission.Id));
            }

            foreach (var permission in allPermissions.Where(p => CoreDeveloperPermissions.Contains(p.Code)))
            {
                db.RolePermissions.Add(new RolePermission(devRole.Id, permission.Id));
            }

            // 3e. Configure Google SSO Identity Provider if client ID is configured
            var googleClientId = !string.IsNullOrWhiteSpace(request.GoogleClientId)
                ? request.GoogleClientId.Trim()
                : configuration["Authentication:Google:ClientId"];

            if (!string.IsNullOrWhiteSpace(googleClientId))
            {
                var idp = new IdentityProvider(tenantId, "Google", IdentityProviderType.Google, googleClientId, "https://accounts.google.com");
                db.IdentityProviders.Add(idp);
            }

            // 3f. Create Initial Administrator User & Assign ADMIN Role
            if (!string.IsNullOrWhiteSpace(adminEmail))
            {
                var adminUser = new User(tenantId, adminEmail, adminName);
                adminUser.VerifyEmail();
                db.Users.Add(adminUser);
                await db.SaveChangesAsync(ct);

                adminUserId = adminUser.Id;
                db.UserRoles.Add(new UserRole(tenantId, adminUserId.Value, adminRole.Id));
            }

            await db.SaveChangesAsync(ct);
            await tx.CommitAsync(ct);

            logger.LogInformation("Tenant {Name} (slug: {Slug}, id: {TenantId}) created successfully with initial admin {AdminEmail}.",
                name, slug, tenantId, adminEmail ?? "(none)");

            var response = new CreateTenantResponse(
                tenantId,
                name,
                slug,
                emailDomain,
                "ACTIVE",
                adminUserId,
                adminEmail,
                normalizedPortals,
                normalizedFeatures,
                createdRoles.ToArray(),
                $"Tenant '{name}' (ID: {tenantId}) provisioned successfully."
            );

            return new(TenantProvisioningOutcome.Success, Response: response);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to provision tenant {Name} (slug: {Slug})", name, slug);
            return new(TenantProvisioningOutcome.DatabaseError, Error: "An internal error occurred while provisioning the tenant.", ErrorCode: "PROVISIONING_FAILED");
        }
    }
}
