using System.Security.Claims;
using Authentication;
using Microsoft.AspNetCore.Authorization;
using TenantContext;

namespace Recruitment.Api.Security;

public static class RecruitmentSecurity
{
    public static IServiceCollection AddRecruitmentSecurity(this IServiceCollection services)
    {
        services.AddScoped<TenantContext.TenantContext>();
        services.AddScoped<ITenantContext>(sp => sp.GetRequiredService<TenantContext.TenantContext>());
        services.AddAuthorization(options =>
        {
            var access = new AuthorizationPolicyBuilder().RequireAuthenticatedUser()
                .RequireAssertion(context => ValidIdentity(context.User) &&
                    Allowed(context.User, context.Resource is HttpContext http &&
                        HttpMethods.IsGet(http.Request.Method) ? "DEMAND_READ" : "DEMAND_WRITE"))
                .Build();
            options.DefaultPolicy = access;
            options.FallbackPolicy = access;
            options.AddPolicy("PortfolioOfferApproval", policy => policy.RequireAuthenticatedUser()
                .RequireAssertion(context => ValidIdentity(context.User) &&
                    HasAnyRole(context.User, "PORTFOLIO_MANAGER", "Portfolio Manager")));
            options.AddPolicy("RecruitmentApprove", policy => policy.RequireAuthenticatedUser()
                .RequireAssertion(context => ValidIdentity(context.User) && AllowedApprove(context.User)));
            options.AddPolicy("EmployeeInternalAccess", policy => policy.RequireAuthenticatedUser()
                .RequireAssertion(context => ValidIdentity(context.User) &&
                    (Allowed(context.User, "DEMAND_READ") || HasRole(context.User, "EMPLOYEE"))));
        });
        return services;
    }

    private static bool ValidIdentity(ClaimsPrincipal user) =>
        PositiveSingleClaim(user, AiWorkHubClaimTypes.TenantId) &&
        PositiveSingleClaim(user, AiWorkHubClaimTypes.UserId);

    private static bool PositiveSingleClaim(ClaimsPrincipal user, string type)
    {
        var claims = user.FindAll(type).ToArray();
        return claims.Length == 1 && long.TryParse(claims[0].Value, out var value) && value > 0;
    }

    private static bool Allowed(ClaimsPrincipal user, string permission) =>
        HasAnyRole(user, "OWNER", "Owner", "ADMIN", "Administrator", "TALENT_ACQUISITION", "Talent Acquisition",
            "PORTFOLIO_MANAGER", "TA_MANAGER", "RECRUITER", "STAFFING_COORDINATOR") ||
        user.HasClaim(AiWorkHubClaimTypes.Permission, permission);

    private static bool AllowedApprove(ClaimsPrincipal user) =>
        HasAnyRole(user, "OWNER", "Owner", "ADMIN", "Administrator", "TALENT_ACQUISITION", "Talent Acquisition",
            "PORTFOLIO_MANAGER", "TA_MANAGER") ||
        user.HasClaim(AiWorkHubClaimTypes.Permission, "DEMAND_APPROVE");

    private static bool HasRole(ClaimsPrincipal user, string role) =>
        user.FindAll(AiWorkHubClaimTypes.Role).Any(c => string.Equals(c.Value, role, StringComparison.OrdinalIgnoreCase));

    private static bool HasAnyRole(ClaimsPrincipal user, params string[] roles) =>
        user.FindAll(AiWorkHubClaimTypes.Role).Any(c => roles.Contains(c.Value, StringComparer.OrdinalIgnoreCase));
}

public sealed class RecruitmentTenantMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context, TenantContext.TenantContext tenant)
    {
        // Authorization has already validated these signed claims. Never use tenant headers/body fields.
        if (context.User.Identity?.IsAuthenticated == true &&
            long.TryParse(context.User.FindFirstValue(AiWorkHubClaimTypes.TenantId), out var tenantId) && tenantId > 0 &&
            long.TryParse(context.User.FindFirstValue(AiWorkHubClaimTypes.UserId), out var userId) && userId > 0)
            tenant.Set(userId, tenantId, context.User.FindAll(AiWorkHubClaimTypes.Role).Select(c => c.Value));
        try
        {
            await next(context);
        }
        catch (Recruitment.Application.Abstractions.External.IntegrationException ex) when (!context.Response.HasStarted)
        {
            context.Response.StatusCode = ex.StatusCode;
            await context.Response.WriteAsJsonAsync(new Microsoft.AspNetCore.Mvc.ProblemDetails
            { Status = ex.StatusCode, Title = "External integration failed", Detail = ex.Message });
        }
        catch (InvalidOperationException ex) when (!context.Response.HasStarted)
        {
            context.Response.StatusCode = StatusCodes.Status409Conflict;
            await context.Response.WriteAsJsonAsync(new { message = ex.Message });
        }
        catch (ArgumentException ex) when (!context.Response.HasStarted)
        {
            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            await context.Response.WriteAsJsonAsync(new { message = ex.Message });
        }
        catch (KeyNotFoundException) when (!context.Response.HasStarted)
        {
            context.Response.StatusCode = StatusCodes.Status404NotFound;
        }
        finally { tenant.Clear(); }
    }
}
