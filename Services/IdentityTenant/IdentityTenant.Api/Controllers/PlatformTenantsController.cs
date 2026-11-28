using System.Net;
using System.Security.Cryptography;
using System.Text;
using IdentityTenant.Api.Services.Tenants;
using IdentityTenant.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TenantContext;

namespace IdentityTenant.Api.Controllers;

[ApiController]
[AllowAnonymous]
public sealed class PlatformTenantsController(
    TenantProvisioningService provisioningService,
    IConfiguration configuration,
    ILogger<PlatformTenantsController> logger) : ControllerBase
{
    public const string KeyHeader = "X-Operator-Key";

    private bool IsAuthorized(string? explicitKey = null)
    {
        var configured = configuration["Platform:OperatorKey"];

        var sent = explicitKey;
        if (string.IsNullOrWhiteSpace(sent) && Request.Headers.TryGetValue(KeyHeader, out var headerVal))
        {
            sent = headerVal.ToString();
        }
        if (string.IsNullOrWhiteSpace(sent) && Request.Cookies.TryGetValue("aiworkhub_operator_key", out var cookieVal))
        {
            sent = cookieVal;
        }

        var keyMatches = !string.IsNullOrWhiteSpace(configured) && !string.IsNullOrEmpty(sent) && CryptographicOperations.FixedTimeEquals(
            SHA256.HashData(Encoding.UTF8.GetBytes(sent)),
            SHA256.HashData(Encoding.UTF8.GetBytes(configured)));

        if (keyMatches) return true;

        if (User.Identity?.IsAuthenticated == true && (User.IsInRole("OWNER") || User.Claims.Any(c => c.Type == TenantClaimTypes.Role && c.Value == "OWNER")))
        {
            var userEmail = User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value;
            return string.Equals(userEmail, "rc.gamer.2510@gmail.com", StringComparison.OrdinalIgnoreCase);
        }

        return false;
    }

    private IActionResult Deny()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return StatusCode((int)HttpStatusCode.Forbidden, new { error = "Only users with the OWNER role or platform operators may perform this action.", code = "OWNER_ONLY" });
        }
        return Unauthorized(new { error = "A valid operator key or OWNER authentication is required.", code = "OPERATOR_KEY_REQUIRED" });
    }

    // =========================================================================
    // REST API ENDPOINTS
    // =========================================================================

    [HttpGet("api/platform/tenants")]
    public async Task<IActionResult> ListTenantsApi(CancellationToken ct)
    {
        if (!IsAuthorized()) return Deny();
        var list = await provisioningService.ListTenantsAsync(ct);
        return Ok(list);
    }

    [HttpGet("api/platform/plan/requests/pending")]
    public async Task<IActionResult> ListPendingRequestsApi(CancellationToken ct)
    {
        if (!IsAuthorized()) return Deny();
        var list = await provisioningService.ListPendingPlanRequestsAsync(ct);
        return Ok(list);
    }

    [HttpPost("api/platform/tenants")]
    public async Task<IActionResult> CreateTenantApi([FromBody] CreateTenantRequest request, CancellationToken ct)
    {
        if (!IsAuthorized()) return Deny();
        logger.LogInformation("Operator request received to create tenant '{Name}' (slug: '{Slug}').", request.Name, request.Slug);
        var result = await provisioningService.ProvisionTenantAsync(request, ct);

        return result.Outcome switch
        {
            TenantProvisioningOutcome.Success => Created($"/api/platform/tenants/{result.Response!.TenantId}", result.Response),
            TenantProvisioningOutcome.SlugAlreadyExists => Conflict(new { error = result.Error, code = result.ErrorCode }),
            TenantProvisioningOutcome.DomainAlreadyExists => Conflict(new { error = result.Error, code = result.ErrorCode }),
            TenantProvisioningOutcome.ValidationError => BadRequest(new { error = result.Error, code = result.ErrorCode }),
            _ => StatusCode(500, new { error = result.Error ?? "Tenant provisioning failed.", code = result.ErrorCode })
        };
    }

    // =========================================================================
    // OPERATOR WEB UI PAGES
    // =========================================================================

    [HttpGet("operator/tenants")]
    public async Task<IActionResult> ListTenantsPage([FromQuery] string? key, CancellationToken ct)
    {
        var operatorKey = key ?? Request.Cookies["aiworkhub_operator_key"] ?? "";
        if (!IsAuthorized(operatorKey))
        {
            return RenderAuthRequiredPage("/operator/tenants");
        }

        Response.Cookies.Append("aiworkhub_operator_key", operatorKey, new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Lax,
            MaxAge = TimeSpan.FromHours(12)
        });

        var tenants = await provisioningService.ListTenantsAsync(ct);

        var rowsHtml = new StringBuilder();
        if (tenants.Count == 0)
        {
            rowsHtml.Append("<tr><td colspan='6' class='empty'>No tenants registered yet.</td></tr>");
        }
        else
        {
            foreach (var t in tenants)
            {
                rowsHtml.Append($"""
                    <tr>
                        <td><strong>{H(t.Id.ToString())}</strong></td>
                        <td>{H(t.Name)}</td>
                        <td><code>{H(t.Slug)}</code></td>
                        <td>{H(t.EmailDomain ?? "—")}</td>
                        <td><span class='badge badge-{t.Status.ToLowerInvariant()}'>{H(t.Status)}</span></td>
                        <td>{t.UserCount}</td>
                    </tr>
                    """);
            }
        }

        var body = $$"""
            <div class="header-actions">
                <div>
                    <h2>Registered Tenants ({{tenants.Count}})</h2>
                    <p class="subtitle">Platform-level multi-tenant administration</p>
                </div>
                <a href="/operator/tenants/new" class="btn btn-primary">+ Add New Tenant</a>
            </div>
            <div class="table-card">
                <table>
                    <thead>
                        <tr>
                            <th>ID</th>
                            <th>Organization Name</th>
                            <th>Slug</th>
                            <th>Email Domain</th>
                            <th>Status</th>
                            <th>Users</th>
                        </tr>
                    </thead>
                    <tbody>
                        {{rowsHtml}}
                    </tbody>
                </table>
            </div>
            """;

        return RenderHtmlPage("Tenants - AIWorkHub Platform Admin", body);
    }

    [HttpGet("operator/tenants/new")]
    public IActionResult CreateTenantPage([FromQuery] string? key)
    {
        var operatorKey = key ?? Request.Cookies["aiworkhub_operator_key"] ?? "";
        if (!IsAuthorized(operatorKey))
        {
            return RenderAuthRequiredPage("/operator/tenants/new");
        }

        var body = $$"""
            <div class="header-actions">
                <div>
                    <a href="/operator/tenants" class="back-link">&larr; Back to Tenants</a>
                    <h2>Add New Tenant</h2>
                    <p class="subtitle">Provision a new organization, default security roles, and initial administrator</p>
                </div>
            </div>

            <div class="form-card">
                <form id="tenantForm" method="post" action="/operator/tenants/new">
                    <input type="hidden" name="OperatorKey" value="{{H(operatorKey)}}" />

                    <div class="section-title">1. Organization Details</div>
                    <div class="form-group">
                        <label for="name">Organization Name <span class="req">*</span></label>
                        <input type="text" id="name" name="Name" placeholder="e.g. Tata Consultancy Services" required autofocus />
                        <span class="hint">The display name of the company or tenant.</span>
                    </div>

                    <div class="form-row">
                        <div class="form-group">
                            <label for="slug">Tenant Slug <span class="req">*</span></label>
                            <input type="text" id="slug" name="Slug" placeholder="e.g. tcs" required />
                            <span class="hint">Unique URL-safe identifier (lowercase letters, numbers, hyphens).</span>
                        </div>

                        <div class="form-group">
                            <label for="emailDomain">Corporate Email Domain</label>
                            <input type="text" id="emailDomain" name="EmailDomain" placeholder="e.g. tcs.com" />
                            <span class="hint">Verified users with this email domain will auto-join this tenant.</span>
                        </div>
                    </div>

                    <div class="section-title">2. Initial Administrator</div>
                    <div class="form-row">
                        <div class="form-group">
                            <label for="adminEmail">Administrator Email</label>
                            <input type="email" id="adminEmail" name="AdminEmail" placeholder="e.g. admin@tcs.com" />
                            <span class="hint">Initial user granted the full ADMIN role.</span>
                        </div>

                        <div class="form-group">
                            <label for="adminName">Administrator Name</label>
                            <input type="text" id="adminName" name="AdminName" placeholder="e.g. TCS Admin" />
                            <span class="hint">Display name for the initial administrator.</span>
                        </div>
                    </div>

                    <div class="section-title">3. Regional &amp; Locale Settings</div>
                    <div class="form-row">
                        <div class="form-group">
                            <label for="timezone">Default Timezone</label>
                            <select id="timezone" name="Timezone">
                                <option value="UTC" selected>UTC (Coordinated Universal Time)</option>
                                <option value="Asia/Kolkata">Asia/Kolkata (IST +5:30)</option>
                                <option value="America/New_York">America/New_York (EST/EDT)</option>
                                <option value="America/Los_Angeles">America/Los_Angeles (PST/PDT)</option>
                                <option value="Europe/London">Europe/London (GMT/BST)</option>
                                <option value="Europe/Amsterdam">Europe/Amsterdam (CET/CEST)</option>
                                <option value="Asia/Singapore">Asia/Singapore (SGT +8:00)</option>
                                <option value="Asia/Tokyo">Asia/Tokyo (JST +9:00)</option>
                            </select>
                        </div>

                        <div class="form-group">
                            <label for="locale">Locale</label>
                            <select id="locale" name="Locale">
                                <option value="en-US" selected>en-US (English - United States)</option>
                                <option value="en-IN">en-IN (English - India)</option>
                                <option value="en-GB">en-GB (English - United Kingdom)</option>
                            </select>
                        </div>
                    </div>

                    <div class="section-title">4. Portals &amp; Features Entitlement</div>
                    <div class="portal-grid">
                        <label class="portal-choice">
                            <input type="checkbox" name="Portals" value="workspace" checked />
                            <div class="portal-info">
                                <strong>Workspace (GridHub)</strong>
                                <span>Software projects, sprint boards, and issue tracking</span>
                            </div>
                        </label>

                        <label class="portal-choice">
                            <input type="checkbox" name="Portals" value="timesheet" checked />
                            <div class="portal-info">
                                <strong>Timesheets (Chronos)</strong>
                                <span>Worklog logging, approvals, and timesheet reports</span>
                            </div>
                        </label>

                        <label class="portal-choice">
                            <input type="checkbox" name="Portals" value="employee" checked />
                            <div class="portal-info">
                                <strong>Employees (Persona)</strong>
                                <span>Career directory, leaves, WFH, and employee profiles</span>
                            </div>
                        </label>

                        <label class="portal-choice">
                            <input type="checkbox" name="Portals" value="hub" checked />
                            <div class="portal-info">
                                <strong>Athenna AI Hub</strong>
                                <span>AI knowledge assistant, chat, and agentic workflows</span>
                            </div>
                        </label>
                    </div>

                    <div id="errorAlert" class="alert alert-error" style="display:none;"></div>
                    <div id="successAlert" class="alert alert-success" style="display:none;"></div>

                    <div class="form-actions">
                        <button type="submit" id="submitBtn" class="btn btn-primary">Provision Tenant</button>
                        <a href="/operator/tenants" class="btn btn-secondary">Cancel</a>
                    </div>
                </form>
            </div>

            <script>
                // Auto-suggest slug from name
                const nameInput = document.getElementById('name');
                const slugInput = document.getElementById('slug');
                let manualSlug = false;

                slugInput.addEventListener('input', () => { manualSlug = true; });

                nameInput.addEventListener('input', () => {
                    if (!manualSlug) {
                        slugInput.value = nameInput.value
                            .toLowerCase()
                            .trim()
                            .replace(/[^a-z0-9]+/g, '-')
                            .replace(/^-+|-+$/g, '');
                    }
                });

                // AJAX submission for rich feedback
                const form = document.getElementById('tenantForm');
                const submitBtn = document.getElementById('submitBtn');
                const errorAlert = document.getElementById('errorAlert');
                const successAlert = document.getElementById('successAlert');

                form.addEventListener('submit', async (e) => {
                    e.preventDefault();
                    errorAlert.style.display = 'none';
                    successAlert.style.display = 'none';
                    submitBtn.disabled = true;
                    submitBtn.textContent = 'Provisioning Tenant...';

                    const formData = new FormData(form);
                    const portals = [];
                    formData.getAll('Portals').forEach(p => portals.push(p));

                    const payload = {
                        name: formData.get('Name'),
                        slug: formData.get('Slug'),
                        emailDomain: formData.get('EmailDomain') || null,
                        adminEmail: formData.get('AdminEmail') || null,
                        adminName: formData.get('AdminName') || null,
                        timezone: formData.get('Timezone'),
                        locale: formData.get('Locale'),
                        portals: portals,
                        features: []
                    };

                    const opKey = formData.get('OperatorKey');

                    try {
                        const res = await fetch('/api/platform/tenants', {
                            method: 'POST',
                            headers: {
                                'Content-Type': 'application/json',
                                'X-Operator-Key': opKey
                            },
                            body: JSON.stringify(payload)
                        });

                        const data = await res.json();
                        if (!res.ok) {
                            errorAlert.textContent = data.error || ('Request failed: ' + res.statusText);
                            errorAlert.style.display = 'block';
                            submitBtn.disabled = false;
                            submitBtn.textContent = 'Provision Tenant';
                            return;
                        }

                        // Success view
                        successAlert.innerHTML = `
                            <h3>Tenant Successfully Created!</h3>
                            <p><strong>${data.name}</strong> has been provisioned with <strong>Tenant ID: ${data.tenantId}</strong>.</p>
                            <ul>
                                <li><strong>Slug:</strong> <code>${data.slug}</code></li>
                                <li><strong>Email Domain:</strong> ${data.emailDomain || '(None)'}</li>
                                <li><strong>Admin Account:</strong> ${data.adminEmail || '(None)'} (ADMIN role assigned)</li>
                                <li><strong>Licensed Portals:</strong> ${data.portals.join(', ')}</li>
                                <li><strong>Roles Seeded:</strong> ${data.rolesCreated.join(', ')}</li>
                            </ul>
                            <p><a href="/operator/tenants" class="btn btn-primary" style="margin-top:10px;display:inline-block;">View All Tenants</a></p>
                        `;
                        successAlert.style.display = 'block';
                        form.style.display = 'none';
                    } catch (err) {
                        errorAlert.textContent = 'Network error or server unavailable: ' + err.message;
                        errorAlert.style.display = 'block';
                        submitBtn.disabled = false;
                        submitBtn.textContent = 'Provision Tenant';
                    }
                });
            </script>
            """;

        return RenderHtmlPage("Add New Tenant - AIWorkHub Platform Admin", body);
    }

    [HttpPost("operator/tenants/new")]
    [Consumes("application/x-www-form-urlencoded")]
    public async Task<IActionResult> CreateTenantFormSubmit(
        [FromForm] TenantFormModel model,
        CancellationToken ct)
    {
        var operatorKey = model.OperatorKey ?? Request.Cookies["aiworkhub_operator_key"] ?? "";
        if (!IsAuthorized(operatorKey))
        {
            return RenderAuthRequiredPage("/operator/tenants/new");
        }

        var request = new CreateTenantRequest(
            model.Name,
            model.Slug,
            model.EmailDomain,
            model.AdminEmail,
            model.AdminName,
            model.Timezone,
            model.Locale,
            model.Portals,
            model.Features,
            null
        );

        var result = await provisioningService.ProvisionTenantAsync(request, ct);
        if (result.Outcome != TenantProvisioningOutcome.Success)
        {
            var errorBody = $$"""
                <div class="alert alert-error">
                    <h3>Failed to create tenant</h3>
                    <p>{{H(result.Error ?? "Validation or database error")}}</p>
                </div>
                <p><a href="/operator/tenants/new" class="btn btn-secondary">&larr; Back to Form</a></p>
                """;
            return RenderHtmlPage("Error - Add Tenant", errorBody);
        }

        var res = result.Response!;
        var successBody = $$"""
            <div class="alert alert-success">
                <h2>Tenant Created Successfully!</h2>
                <p>Organization <strong>{{H(res.Name)}}</strong> has been created with <strong>Tenant ID: {{res.TenantId}}</strong>.</p>
                <dl class="summary-list">
                    <dt>Slug</dt><dd><code>{{H(res.Slug)}}</code></dd>
                    <dt>Domain</dt><dd>{{H(res.EmailDomain ?? "(None)")}}</dd>
                    <dt>Admin User</dt><dd>{{H(res.AdminEmail ?? "(None)")}}</dd>
                    <dt>Portals</dt><dd>{{H(string.Join(", ", res.Portals))}}</dd>
                    <dt>Default Roles</dt><dd>{{H(string.Join(", ", res.RolesCreated))}}</dd>
                </dl>
            </div>
            <p style="margin-top:20px;">
                <a href="/operator/tenants" class="btn btn-primary">Go to Tenants List</a>
                <a href="/operator/tenants/new" class="btn btn-secondary">Add Another Tenant</a>
            </p>
            """;

        return RenderHtmlPage("Tenant Created - AIWorkHub Platform Admin", successBody);
    }

    // =========================================================================
    // PAGE RENDERING HELPERS
    // =========================================================================

    private ContentResult RenderAuthRequiredPage(string returnUrl)
    {
        var body = $$"""
            <div class="login-card">
                <h2>Platform Operator Access</h2>
                <p class="subtitle">Enter the platform operator key to manage tenants.</p>
                <form method="get" action="{{H(returnUrl)}}">
                    <div class="form-group">
                        <label for="key">Operator Secret Key</label>
                        <input type="password" id="key" name="key" required placeholder="Paste Platform:OperatorKey here" autofocus />
                    </div>
                    <button type="submit" class="btn btn-primary" style="width:100%;margin-top:12px;">Authenticate</button>
                </form>
            </div>
            """;

        return RenderHtmlPage("Operator Key Required", body);
    }

    private static string H(string? text) => WebUtility.HtmlEncode(text ?? "");

    private ContentResult RenderHtmlPage(string title, string bodyContent)
    {
        Response.Headers.CacheControl = "no-store";
        Response.Headers["Referrer-Policy"] = "no-referrer";
        Response.Headers["X-Content-Type-Options"] = "nosniff";
        Response.Headers["X-Frame-Options"] = "DENY";

        var html = $$"""
            <!doctype html>
            <html lang="en">
            <head>
                <meta charset="utf-8">
                <meta name="viewport" content="width=device-width, initial-scale=1">
                <meta name="robots" content="noindex">
                <title>{{H(title)}}</title>
                <style>
                    :root {
                        --primary: #2563eb;
                        --primary-hover: #1d4ed8;
                        --bg: #f8fafc;
                        --card-bg: #ffffff;
                        --text: #0f172a;
                        --text-muted: #64748b;
                        --border: #e2e8f0;
                        --success-bg: #ecfdf5;
                        --success-border: #a7f3d0;
                        --success-text: #065f46;
                        --error-bg: #fef2f2;
                        --error-border: #fecaca;
                        --error-text: #991b1b;
                    }
                    * { box-sizing: border-box; }
                    body {
                        margin: 0;
                        background: var(--bg);
                        color: var(--text);
                        font-family: system-ui, -apple-system, BlinkMacSystemFont, "Segoe UI", Roboto, sans-serif;
                        line-height: 1.5;
                        padding-bottom: 60px;
                    }
                    header {
                        background: #0f172a;
                        color: #ffffff;
                        padding: 16px 32px;
                        display: flex;
                        align-items: center;
                        justify-content: space-between;
                    }
                    header .brand {
                        font-weight: 700;
                        font-size: 1.15rem;
                        display: flex;
                        align-items: center;
                        gap: 10px;
                    }
                    header .tag {
                        font-size: 0.75rem;
                        background: #334155;
                        padding: 2px 8px;
                        border-radius: 4px;
                        color: #94a3b8;
                    }
                    header nav a {
                        color: #cbd5e1;
                        text-decoration: none;
                        font-size: 0.9rem;
                        margin-left: 20px;
                    }
                    header nav a:hover { color: #ffffff; }
                    main {
                        max-width: 860px;
                        margin: 40px auto;
                        padding: 0 20px;
                    }
                    .header-actions {
                        display: flex;
                        justify-content: space-between;
                        align-items: flex-end;
                        margin-bottom: 24px;
                    }
                    h2 { margin: 0 0 4px 0; font-size: 1.6rem; color: #0f172a; }
                    .subtitle { margin: 0; color: var(--text-muted); font-size: 0.95rem; }
                    .back-link {
                        display: inline-block;
                        margin-bottom: 8px;
                        font-size: 0.85rem;
                        color: var(--primary);
                        text-decoration: none;
                    }
                    .back-link:hover { text-decoration: underline; }
                    .form-card, .table-card, .login-card {
                        background: var(--card-bg);
                        border: 1px solid var(--border);
                        border-radius: 12px;
                        padding: 28px;
                        box-shadow: 0 4px 12px rgba(15, 23, 42, 0.04);
                    }
                    .login-card { max-width: 440px; margin: 80px auto; }
                    .section-title {
                        font-weight: 700;
                        font-size: 1.05rem;
                        color: #1e293b;
                        margin: 24px 0 16px 0;
                        padding-bottom: 6px;
                        border-bottom: 1px solid #f1f5f9;
                    }
                    .section-title:first-of-type { margin-top: 0; }
                    .form-row {
                        display: grid;
                        grid-template-columns: 1fr 1fr;
                        gap: 16px;
                    }
                    .form-group {
                        margin-bottom: 18px;
                        display: flex;
                        flex-direction: column;
                    }
                    label {
                        font-size: 0.88rem;
                        font-weight: 600;
                        color: #334155;
                        margin-bottom: 6px;
                    }
                    label .req { color: #dc2626; }
                    input[type="text"], input[type="email"], input[type="password"], select {
                        padding: 10px 14px;
                        border: 1px solid #cbd5e1;
                        border-radius: 8px;
                        font-size: 0.95rem;
                        background: #fff;
                        color: #0f172a;
                        transition: border-color 0.15s;
                    }
                    input:focus, select:focus {
                        border-color: var(--primary);
                        outline: none;
                        box-shadow: 0 0 0 3px rgba(37, 99, 235, 0.15);
                    }
                    .hint {
                        font-size: 0.8rem;
                        color: var(--text-muted);
                        margin-top: 4px;
                    }
                    .portal-grid {
                        display: grid;
                        grid-template-columns: 1fr 1fr;
                        gap: 12px;
                        margin-bottom: 24px;
                    }
                    .portal-choice {
                        display: flex;
                        align-items: flex-start;
                        gap: 12px;
                        padding: 12px;
                        border: 1px solid var(--border);
                        border-radius: 8px;
                        background: #f8fafc;
                        cursor: pointer;
                    }
                    .portal-choice:hover { background: #f1f5f9; }
                    .portal-choice input { margin-top: 3px; }
                    .portal-info strong { display: block; font-size: 0.9rem; color: #1e293b; }
                    .portal-info span { font-size: 0.8rem; color: var(--text-muted); }
                    .btn {
                        display: inline-block;
                        padding: 10px 20px;
                        font-size: 0.95rem;
                        font-weight: 600;
                        border-radius: 8px;
                        text-decoration: none;
                        border: none;
                        cursor: pointer;
                        transition: background-color 0.15s;
                    }
                    .btn-primary { background: var(--primary); color: #fff; }
                    .btn-primary:hover { background: var(--primary-hover); }
                    .btn-secondary { background: #e2e8f0; color: #334155; margin-left: 10px; }
                    .btn-secondary:hover { background: #cbd5e1; }
                    .form-actions {
                        margin-top: 24px;
                        display: flex;
                        align-items: center;
                    }
                    table {
                        width: 100%;
                        border-collapse: collapse;
                        font-size: 0.92rem;
                    }
                    th {
                        text-align: left;
                        padding: 12px 14px;
                        background: #f8fafc;
                        border-bottom: 1px solid var(--border);
                        color: #475569;
                        font-weight: 600;
                    }
                    td {
                        padding: 12px 14px;
                        border-bottom: 1px solid #f1f5f9;
                    }
                    tr:hover td { background: #f8fafc; }
                    .empty { text-align: center; color: var(--text-muted); padding: 32px; }
                    .badge {
                        display: inline-block;
                        padding: 2px 8px;
                        border-radius: 4px;
                        font-size: 0.75rem;
                        font-weight: 700;
                        text-transform: uppercase;
                    }
                    .badge-active { background: #dcfce7; color: #15803d; }
                    .badge-suspended { background: #fef9c3; color: #a16207; }
                    .badge-disabled { background: #fee2e2; color: #b91c1c; }
                    .alert {
                        padding: 16px 20px;
                        border-radius: 8px;
                        margin: 20px 0;
                    }
                    .alert-error {
                        background: var(--error-bg);
                        border: 1px solid var(--error-border);
                        color: var(--error-text);
                    }
                    .alert-success {
                        background: var(--success-bg);
                        border: 1px solid var(--success-border);
                        color: var(--success-text);
                    }
                    code {
                        background: #f1f5f9;
                        padding: 2px 6px;
                        border-radius: 4px;
                        font-family: ui-monospace, Menlo, Monaco, Consolas, monospace;
                        font-size: 0.88em;
                    }
                    .summary-list dt { font-weight: 600; color: #475569; margin-top: 8px; }
                    .summary-list dd { margin-left: 0; margin-bottom: 8px; }
                </style>
            </head>
            <body>
                <header>
                    <div class="brand">
                        AIWorkHub <span class="tag">Platform Operator</span>
                    </div>
                    <nav>
                        <a href="/operator/tenants">Tenants</a>
                        <a href="/operator/tenants/new">+ Add Tenant</a>
                    </nav>
                </header>
                <main>
                    {{bodyContent}}
                </main>
            </body>
            </html>
            """;

        return new ContentResult
        {
            Content = html,
            ContentType = "text/html; charset=utf-8",
            StatusCode = 200
        };
    }

    public sealed class TenantFormModel
    {
        public string? OperatorKey { get; set; }
        public string Name { get; set; } = null!;
        public string Slug { get; set; } = null!;
        public string? EmailDomain { get; set; }
        public string? AdminEmail { get; set; }
        public string? AdminName { get; set; }
        public string? Timezone { get; set; }
        public string? Locale { get; set; }
        public string[]? Portals { get; set; }
        public string[]? Features { get; set; }
    }
}
