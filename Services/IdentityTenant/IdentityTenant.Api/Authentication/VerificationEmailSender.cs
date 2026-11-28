using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Logging;

namespace IdentityTenant.Api.Authentication;

public interface IVerificationEmailSender
{
    bool IsConfigured { get; }
    Task SendAsync(string email, string token, CancellationToken ct);
    Task SendTemporaryPasswordAsync(string email, string displayName, string temporaryPassword, DateTimeOffset expiresAt, CancellationToken ct);
    Task SendPasswordResetAsync(string email, string token, CancellationToken ct);
}

public sealed class VerificationEmailSender(
    IConfiguration config,
    IHostEnvironment environment,
    ILogger<VerificationEmailSender> logger)
    : IVerificationEmailSender
{
    public bool IsConfigured => !string.IsNullOrWhiteSpace(config["Smtp:Host"]) &&
                                MailAddress.TryCreate(config["Smtp:From"], out _) &&
                                Uri.TryCreate(config["Frontend:BaseUrl"], UriKind.Absolute, out var uri) &&
                                (uri.Scheme == "https" ||
                                 (environment.IsDevelopment() && uri.Scheme == "http"));

    public async Task SendAsync(string email, string token, CancellationToken ct)
    {
        var endpoint = new Uri(new Uri(config["Frontend:BaseUrl"] ?? "https://landing-85fe8.web.app"), "/verify-email");
        var url = endpoint.AbsoluteUri + "#token=" + Uri.EscapeDataString(token);

        logger.LogInformation("[EMAIL VERIFICATION] To: {Email}, Link: {Url}", email, url);

        if (!IsConfigured) return;

        using var message = new MailMessage(config["Smtp:From"]!, email)
        {
            Subject = "Verify your AIWorkHub company email",
            Body = $"Open this link to verify your email and choose your password:\n\n{url}\n\nThis link expires in 30 minutes and can be used once. If you did not request this, ignore this email.",
            IsBodyHtml = false
        };
        await DeliverAsync(message, ct);
    }

    public async Task SendTemporaryPasswordAsync(string email, string displayName, string temporaryPassword, DateTimeOffset expiresAt, CancellationToken ct)
    {
        var expiryDays = (int)Math.Max(1, Math.Round((expiresAt - DateTimeOffset.UtcNow).TotalDays));
        logger.LogInformation("[TEMPORARY PASSWORD ISSUED] To: {Email}, Password: {TempPassword}, Expires in: {Days} days ({ExpiresAt:u})",
            email, temporaryPassword, expiryDays, expiresAt);

        if (!IsConfigured) return;

        var loginUrl = config["Frontend:BaseUrl"] ?? "https://landing-85fe8.web.app";
        using var message = new MailMessage(config["Smtp:From"]!, email)
        {
            Subject = "Your AIWorkHub Account - Temporary Direct Login Password",
            Body = $"""
                Hello {displayName},

                Welcome to AIWorkHub! You recently signed in with Google SSO.

                As part of your account setup, a temporary password has been generated for direct email/password login:

                Temporary Password: {temporaryPassword}
                Expiration: {expiresAt:u} (Valid for {expiryDays} days)

                Sign in at: {loginUrl}

                IMPORTANT:
                - If you do not change your password within {expiryDays} days, this temporary password will expire.
                - After expiration, direct password logins will be blocked until you reset your password.
                - You can still log in anytime using Google SSO.

                Thank you,
                The AIWorkHub Team
                """,
            IsBodyHtml = false
        };
        await DeliverAsync(message, ct);
    }

    public async Task SendPasswordResetAsync(string email, string token, CancellationToken ct)
    {
        var baseUrl = config["Frontend:BaseUrl"] ?? "https://landing-85fe8.web.app";
        var endpoint = new Uri(new Uri(baseUrl), "/reset-password");
        var url = endpoint.AbsoluteUri + "#token=" + Uri.EscapeDataString(token);

        logger.LogInformation("[PASSWORD RESET] Reset link generated for {Email}: {Url}", email, url);

        if (!IsConfigured) return;

        using var message = new MailMessage(config["Smtp:From"]!, email)
        {
            Subject = "AIWorkHub - Reset Your Password",
            Body = $"""
                Hello,

                We received a request to set or reset the password for your AIWorkHub account ({email}).

                To set a new password, please open the following link:

                {url}

                This link will expire in 1 hour. If you did not request this, you can safely ignore this email.

                Note: You can always sign in immediately without a password by using your organization's Google SSO.

                Thank you,
                The AIWorkHub Team
                """,
            IsBodyHtml = false
        };
        await DeliverAsync(message, ct);
    }

    private async Task DeliverAsync(MailMessage message, CancellationToken ct)
    {
        using var smtp = new SmtpClient(config["Smtp:Host"], config.GetValue("Smtp:Port", 587))
        {
            EnableSsl = !environment.IsDevelopment() || config.GetValue("Smtp:EnableSsl", true),
            UseDefaultCredentials = false,
            Credentials = string.IsNullOrWhiteSpace(config["Smtp:Username"])
                ? null
                : new NetworkCredential(config["Smtp:Username"], config["Smtp:Password"])
        };
        await smtp.SendMailAsync(message, ct);
    }
}