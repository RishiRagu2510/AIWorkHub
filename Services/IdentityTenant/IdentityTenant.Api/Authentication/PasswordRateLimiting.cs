using System.Threading.RateLimiting;

namespace IdentityTenant.Api.Authentication;

public static class PasswordRateLimiting
{
    public static IServiceCollection AddPasswordRateLimiting(this IServiceCollection services, bool development)
    {
        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = 429;
            options.AddPolicy("password-auth", context => RateLimitPartition.GetFixedWindowLimiter(
                context.Connection.RemoteIpAddress?.MapToIPv6().ToString() ?? "unknown",
                _ => new FixedWindowRateLimiterOptions
                { PermitLimit = development ? 200 : 10, Window = TimeSpan.FromMinutes(1), QueueLimit = 0 }));
        });
        return services;
    }
}
