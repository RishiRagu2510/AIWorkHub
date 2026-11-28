using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace IdentityTenant.Api.Authentication;

public sealed class PortalCookieManager : ICookieManager
{
    private readonly ChunkingCookieManager inner = new();

    public string? GetRequestCookie(HttpContext context, string key)
    {
        var value = inner.GetRequestCookie(context, Key(context, key));
        if (string.IsNullOrWhiteSpace(value) && Key(context, key) != key)
        {
            value = inner.GetRequestCookie(context, key);
        }
        return value;
    }

    public void AppendResponseCookie(HttpContext context, string key, string? value, CookieOptions options)
    {
        inner.AppendResponseCookie(context, Key(context, key), value, options);
    }

    public void DeleteCookie(HttpContext context, string key, CookieOptions options)
    {
        inner.DeleteCookie(context, Key(context, key), options);
        if (Key(context, key) != key)
        {
            inner.DeleteCookie(context, key, options);
        }
    }

    public static string Key(HttpContext context, string key)
    {
        var authority = (context.Request.Host.Value ?? "").ToLowerInvariant();
        if (authority.Contains("localhost") || authority.Contains("127.0.0.1") || authority.StartsWith("identity"))
        {
            return key;
        }
        var suffix = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(authority)))[..24];
        return $"{key}.{suffix}";
    }
}