using System.ComponentModel.DataAnnotations;

namespace IdentityTenant.Contracts;

public sealed record CreateTenantRequest(
    [Required] [StringLength(200, MinimumLength = 2)] string Name,
    [Required] [StringLength(100, MinimumLength = 2)] string Slug,
    [StringLength(253)] string? EmailDomain = null,
    [EmailAddress] [StringLength(320)] string? AdminEmail = null,
    [StringLength(200)] string? AdminName = null,
    string? Timezone = "UTC",
    string? Locale = "en-US",
    string[]? Portals = null,
    string[]? Features = null,
    string? GoogleClientId = null
);

public sealed record CreateTenantResponse(
    long TenantId,
    string Name,
    string Slug,
    string? EmailDomain,
    string Status,
    long? AdminUserId,
    string? AdminEmail,
    string[] Portals,
    string[] Features,
    string[] RolesCreated,
    string Message
);

public sealed record TenantSummaryDto(
    long Id,
    string Name,
    string Slug,
    string? EmailDomain,
    string Status,
    int UserCount,
    DateTimeOffset CreatedAt,
    string[]? Portals = null,
    string[]? Features = null,
    int PendingRequestsCount = 0
);

public sealed record PlatformPendingRequestDto(
    string Id,
    long TenantId,
    string TenantName,
    string TenantSlug,
    string Kind,
    string Name,
    long UserId,
    string UserName,
    string? Note,
    DateTimeOffset CreatedAt,
    bool IsCancellation
);

public sealed record UpdateTenantPlanRequest(
    [Required] string[] Portals,
    string[]? Features = null
);
