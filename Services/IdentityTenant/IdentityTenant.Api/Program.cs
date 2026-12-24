using OperationalHealth;
using TrustedForwarding;
using System.Net;
using System.Threading.RateLimiting;
using Authentication;
using Authorization;
using IdentityTenant.Api.Authentication;
using IdentityTenant.Api.Configuration;
using IdentityTenant.Api.Controllers;
using IdentityTenant.Api.Middleware;
using IdentityTenant.Api.Services.Invitations;
using IdentityTenant.Api.Services.Tenants;
using IdentityTenant.Api.Services.Timesheets;
using IdentityTenant.Application.Abstractions.Persistence;
using IdentityTenant.Application.Abstractions.Services;
using IdentityTenant.Application.Plans;
using IdentityTenant.Application.Services;
using IdentityTenant.Domain.Entities;
using IdentityTenant.Infrastructure.Persistence;
using IdentityTenant.Infrastructure.Persistence.Repositories;
using Kafka;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using TenantContext;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddOnboardingApproval(builder.Configuration);
builder.Services.AddScoped<PasswordLoginService>();
builder.Services.AddScoped<IVerificationEmailSender, VerificationEmailSender>();
builder.Services.AddSingleton<OperatorActionTokens>();
builder.Services.AddSingleton<IAccessRequestNotifier, AccessRequestEmailNotifier>();
builder.Services.Configure<PasswordHasherOptions>(o => o.IterationCount = 210000);
builder.Services.AddScoped<IPasswordHasher<LocalCredential>,
    PasswordHasher<LocalCredential>>();
builder.Services.AddScoped<IdentityTenant.Application.Abstractions.Services.IPasswordHashingService, IdentityTenant.Infrastructure.Services.PasswordHashingService>();
builder.Services.AddPasswordRateLimiting(builder.Environment.IsDevelopment());
builder.Services.AddTrustedForwarding(builder.Configuration);
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddOptions<LoginSessionOptions>()
    .Bind(builder.Configuration.GetSection("Authentication:Session"))
    .Validate(settings => settings.IdleHours > 0 && settings.AbsoluteDays > 0 &&
                          settings.AbsoluteDays <= 90 && settings.IdleHours <= settings.AbsoluteDays * 24,
        "Session idle hours must be positive and no longer than the absolute lifetime (1–90 days).")
    .ValidateOnStart();
builder.Services.AddScoped<LoginSessionService>();
var protection = builder.Services.AddDataProtection().SetApplicationName("AIWorkHub.IdentityTenant");
var keyPath = builder.Configuration["Authentication:Session:KeyRingPath"];
if (!string.IsNullOrWhiteSpace(keyPath))
    protection.PersistKeysToFileSystem(new DirectoryInfo(keyPath));
else if (!builder.Environment.IsDevelopment())
    throw new InvalidOperationException(
        "Authentication:Session:KeyRingPath must identify durable protected key storage.");
builder.Services.AddAntiforgery(options =>
{
    options.HeaderName = "X-Google-CSRF";
    options.Cookie.Name = "AIWorkHub.GoogleCsrf";
    options.Cookie.SameSite = SameSiteMode.None;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    options.Cookie.HttpOnly = true;

    var domain = builder.Configuration["Authentication:CookieDomain"]
        ?? Environment.GetEnvironmentVariable("COOKIE_DOMAIN");
    if (!string.IsNullOrWhiteSpace(domain))
    {
        options.Cookie.Domain = domain;
    }
    if (!builder.Environment.IsDevelopment())
    {
        options.Cookie.Extensions.Add("Partitioned");
    }
});
builder.Services.AddSingleton<IGoogleCredentialValidator,
    GoogleCredentialValidator>();
builder.Services.AddScoped<CompanyPrincipalService>();
builder.Services.AddScoped<IUserDirectory, UserDirectory>();

builder.Services.AddDbContext<IdentityTenantDbContext>(options =>
{
    var connectionString =
        builder.Configuration.GetConnectionString("IdentityTenant");

    if (string.IsNullOrWhiteSpace(connectionString))
        throw new InvalidOperationException(
            "IdentityTenant database connection string is not configured.");

    options.UseNpgsql(connectionString);
});


builder.Services.AddScoped<TenantService>();
builder.Services.AddScoped<TenantProvisioningService>();
builder.Services.AddScoped<IUserProvisioningService, UserProvisioningService>();
builder.Services.AddScoped<IMembershipRepository, MembershipRepository>();


builder.Services.AddScoped<ITenantRepository, TenantRepository>();
builder.Services.AddScoped<ITenantPlanStore, TenantPlanStore>();
builder.Services.AddScoped<TenantPlanService>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<
    IUserExternalIdentityRepository,
    UserExternalIdentityRepository>();
builder.Services.AddScoped<
    IIdentityProviderRepository,
    IdentityProviderRepository>();
builder.Services.AddScoped<IRoleRepository, RoleRepository>();
builder.Services.AddScoped<IUserRoleRepository, UserRoleRepository>();
builder.Services.AddScoped<
    IUserPermissionRepository,
    UserPermissionRepository>();

builder.Services.AddScoped<IUnitOfWork>(sp =>
    sp.GetRequiredService<IdentityTenantDbContext>());


builder.Services.AddScoped<TenantContext.TenantContext>();

builder.Services.AddScoped<ITenantContext>(serviceProvider =>
    serviceProvider.GetRequiredService<TenantContext.TenantContext>());


builder.Services.Configure<JwtSettings>(
    builder.Configuration.GetSection(
        JwtSettings.SectionName));

builder.Services.AddSingleton<
    IAccessTokenService,
    JwtAccessTokenService>();

builder.Services.AddAiWorkHubJwtAuthentication(builder.Configuration);

builder.Services
    .AddAuthentication(IdentityCookieConfiguration.ConfigureAuthentication)
    .AddCookie(options =>
    {
        IdentityCookieConfiguration.ConfigureCookie(options, builder.Configuration["Authentication:CookieDomain"]);
    })
    .AddGoogleOpenIdConnect(options =>
    {
        var clientId =
            builder.Configuration["Authentication:Google:ClientId"];

        var clientSecret =
            builder.Configuration["Authentication:Google:ClientSecret"];

        if (string.IsNullOrWhiteSpace(clientId))
            throw new InvalidOperationException(
                "Google OAuth client ID is not configured.");

        if (string.IsNullOrWhiteSpace(clientSecret))
            throw new InvalidOperationException(
                "Google OAuth client secret is not configured.");

        options.ClientId = clientId;
        options.ClientSecret = clientSecret;
        options.CallbackPath = "/signin-oidc";
        options.ResponseType = "code";
        options.ResponseMode = "query";
        options.UsePkce = true;

        options.SaveTokens = false;

        options.TokenValidationParameters.NameClaimType = "name";

        options.TokenValidationParameters.RoleClaimType =
            TenantClaimTypes.Role;

        if (builder.Environment.IsDevelopment())
        {
            options.CorrelationCookie.SameSite = SameSiteMode.Lax;
            options.CorrelationCookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
            options.NonceCookie.SameSite = SameSiteMode.Lax;
            options.NonceCookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
        }

        options.Events.OnRemoteFailure = context =>
        {
            context.HandleResponse();
            var frontendBaseUrl = builder.Configuration["Frontend:BaseUrl"];
            if (string.IsNullOrWhiteSpace(frontendBaseUrl) && builder.Environment.IsDevelopment())
                frontendBaseUrl = "http://localhost:5173";

            if (Uri.TryCreate(frontendBaseUrl, UriKind.Absolute, out var frontendUri) &&
                (frontendUri.Scheme == Uri.UriSchemeHttps ||
                 (builder.Environment.IsDevelopment() && frontendUri.Scheme == Uri.UriSchemeHttp)))
            {
                var callback = new Uri(frontendUri, "/auth/callback").AbsoluteUri;
                context.Response.Redirect(QueryHelpers.AddQueryString(
                    callback, "error", "GOOGLE_SIGN_IN_FAILED"));
            }
            else
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            }

            return Task.CompletedTask;
        };

        options.Events.OnTicketReceived = CompanyGoogleTicket.HandleAsync;
    });

builder.Services.PostConfigure<CookieAuthenticationOptions>(CookieAuthenticationDefaults.AuthenticationScheme,
    options => options.TicketDataFormat = new CompactSessionTicketFormat(options.TicketDataFormat));
builder.WebHost.ConfigureKestrel(options => options.Limits.MaxRequestHeadersTotalSize = 64 * 1024);

builder.Services.AddAuthorization();

builder.Services.AddPermissionAuthorization();

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<InvitationService>();
builder.Services.AddScoped<TimesheetApproverService>();
builder.Services.AddAiWorkHubKafka(builder.Configuration);
builder.Services.AddScoped<IdentityTenant.Infrastructure.Messaging.CandidateHiredProcessor>();
builder.Services.AddHostedService<IdentityTenant.Infrastructure.Messaging.CandidateHiredConsumer>();

builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = Microsoft.AspNetCore.HttpOverrides.ForwardedHeaders.XForwardedFor | Microsoft.AspNetCore.HttpOverrides.ForwardedHeaders.XForwardedProto;
    options.KnownNetworks.Clear();
    options.KnownProxies.Clear();
});

var app = builder.Build();
app.UseForwardedHeaders();
app.UseOperationalHealth(async (context, ct) =>
{
    var db = context.RequestServices.GetRequiredService<IdentityTenantDbContext>();
    if (!await db.Database.CanConnectAsync(ct)) return false;
    await db.Database.ExecuteSqlRawAsync("SELECT event_id FROM candidate_hired_inbox LIMIT 0", ct);
    return true;
});

app.UseForwardedHeaders();
app.UseHttpsRedirection();

app.UseRateLimiter();

app.UseAuthentication();

app.UseMiddleware<TenantContextMiddleware>();

app.UseAuthorization();

app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    try
    {
        var db = scope.ServiceProvider.GetRequiredService<IdentityTenantDbContext>();
        db.Database.Migrate();

        db.Database.ExecuteSqlRaw("""
            ALTER TABLE local_credentials ADD COLUMN IF NOT EXISTS is_temporary BOOLEAN NOT NULL DEFAULT FALSE;
            ALTER TABLE local_credentials ADD COLUMN IF NOT EXISTS must_change_password BOOLEAN NOT NULL DEFAULT FALSE;
            ALTER TABLE local_credentials ADD COLUMN IF NOT EXISTS password_expires_at TIMESTAMP WITH TIME ZONE NULL;
            ALTER TABLE local_credentials ADD COLUMN IF NOT EXISTS temp_password_issued_at TIMESTAMP WITH TIME ZONE NULL;
        """);

        var config = scope.ServiceProvider.GetRequiredService<IConfiguration>();
        var googleClientId = config["Authentication:Google:ClientId"];
        if (!string.IsNullOrWhiteSpace(googleClientId) && !db.IdentityProviders.Any())
        {
            var seedSql = """
                INSERT INTO tenants(name, slug, email_domain, status)
                SELECT 'Grid Dynamics', 'grid-dynamics', 'griddynamics.com', 'ACTIVE'
                WHERE NOT EXISTS (SELECT 1 FROM tenants WHERE lower(email_domain)='griddynamics.com');

                INSERT INTO tenant_settings(tenant_id)
                SELECT id FROM tenants WHERE lower(email_domain)='griddynamics.com'
                ON CONFLICT (tenant_id) DO NOTHING;

                INSERT INTO roles(tenant_id,code,name,description)
                SELECT t.id, r.code,r.name,r.description FROM tenants t CROSS JOIN (VALUES
                 ('OWNER','Owner','Organization owner with full access to manage tenants and billing/plans'),
                 ('ADMIN','Administrator','Organization administration'),
                 ('DEVELOPER','Developer','Assigned project and issue access')
                ) r(code,name,description) WHERE lower(t.email_domain)='griddynamics.com'
                ON CONFLICT (tenant_id,code) DO NOTHING;

                INSERT INTO role_permissions(role_id,permission_id)
                SELECT r.id,p.id FROM roles r JOIN tenants t ON t.id=r.tenant_id CROSS JOIN permissions p
                WHERE lower(t.email_domain)='griddynamics.com' AND (r.code='OWNER' OR r.code='ADMIN' OR
                 (r.code='DEVELOPER' AND p.code IN ('USER_VIEW','TEAM_VIEW','PROJECT_VIEW','ISSUE_VIEW',
                 'ISSUE_CREATE','ISSUE_UPDATE','ISSUE_ASSIGN','ISSUE_TRANSITION','ISSUE_COMMENT_CREATE',
                 'WORKLOG_VIEW','WORKLOG_CREATE','WORKLOG_UPDATE','WORKLOG_DELETE','TIMESHEET_VIEW','EMPLOYEE_VIEW','EMPLOYEE_UPDATE_SELF')))
                ON CONFLICT DO NOTHING;

                INSERT INTO identity_providers(tenant_id,provider_name,provider_type,client_id,authority,enabled)
                SELECT t.id,'Google','GOOGLE',{0},'https://accounts.google.com',true
                FROM tenants t WHERE lower(t.email_domain)='griddynamics.com'
                AND NOT EXISTS (SELECT 1 FROM identity_providers p WHERE p.tenant_id=t.id AND p.provider_type='GOOGLE');

                INSERT INTO users(tenant_id,email,display_name,status,email_verified)
                SELECT id,'rc.gamer.2510@gmail.com','rc.gamer.2510@gmail.com','ACTIVE',true
                FROM tenants t WHERE lower(email_domain)='griddynamics.com'
                AND NOT EXISTS (SELECT 1 FROM users u WHERE u.tenant_id=t.id AND lower(u.email)='rc.gamer.2510@gmail.com');

                INSERT INTO user_roles(tenant_id,user_id,role_id)
                SELECT t.id,u.id,r.id FROM tenants t JOIN users u ON u.tenant_id=t.id JOIN roles r ON r.tenant_id=t.id
                WHERE lower(t.email_domain)='griddynamics.com' AND lower(u.email)='rc.gamer.2510@gmail.com' AND (r.code='OWNER' OR r.code='ADMIN')
                ON CONFLICT DO NOTHING;

                INSERT INTO local_credentials(user_id, password_hash, failed_attempts, created_at, updated_at)
                SELECT u.id, 'AQAAAAIAAzRQAAAAEKhGC0KqInyO3Qur7Uavj0pcnIkD9tstiUysz1GTa3kX4X/d/FJ042aubefMs+xPxw==', 0, now(), now()
                FROM users u JOIN tenants t ON t.id=u.tenant_id
                WHERE lower(u.email)='rc.gamer.2510@gmail.com'
                ON CONFLICT (user_id) DO UPDATE SET password_hash = EXCLUDED.password_hash;
                """;
            db.Database.ExecuteSqlRaw(seedSql, googleClientId);
            app.Logger.LogInformation("IdentityTenant auto-seeded default tenant, roles, and Google identity provider successfully.");
        }
    }
    catch (Exception ex)
    {
        app.Logger.LogWarning(ex, "IdentityTenant database auto-migration/seed skipped or failed on startup.");
    }
}

app.Run();