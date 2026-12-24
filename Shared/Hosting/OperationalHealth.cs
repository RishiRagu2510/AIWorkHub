using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

namespace OperationalHealth;

public static class HealthEndpoints
{
    // Before HTTPS redirection/auth: load balancers probe internal HTTP without credentials.
    public static void UseOperationalHealth(this WebApplication app, Func<HttpContext, CancellationToken, Task<bool>> ready)
    {
        app.Use(async (context, next) =>
        {
            if (context.Request.Path != "/health/live" && context.Request.Path != "/health/ready")
            {
                await next(context);
                return;
            }
            var healthy = true;
            if (context.Request.Path == "/health/ready")
            {
                using var timeout = CancellationTokenSource.CreateLinkedTokenSource(context.RequestAborted);
                timeout.CancelAfter(TimeSpan.FromSeconds(3));
                try { healthy = await ready(context, timeout.Token).WaitAsync(timeout.Token); }
                catch { healthy = false; }
            }
            context.Response.StatusCode = healthy ? 200 : 503;
            context.Response.Headers.CacheControl = "no-store";
            await context.Response.WriteAsync(healthy ? "Healthy" : "Not ready");
        });
    }
}
