using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Recruitment.Application.Abstractions.External;

namespace Recruitment.Infrastructure.External;

public class GmailEmailService : IEmailService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;
    private readonly ILogger<GmailEmailService> _logger;

    public GmailEmailService(HttpClient httpClient, IConfiguration configuration, ILogger<GmailEmailService> logger)
    {
        _httpClient = httpClient;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task SendEmailAsync(string toEmail, string subject, string bodyText, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(toEmail)) return;

        try
        {
            var accessToken = await GetAccessTokenAsync(ct);
            if (string.IsNullOrWhiteSpace(accessToken))
            {
                _logger.LogWarning("GmailEmailService: No OAuth access token available; skipping email to {ToEmail}.", toEmail);
                return;
            }

            var rawMessage =
                $"To: {toEmail}\r\n" +
                $"Subject: {subject}\r\n" +
                "Content-Type: text/plain; charset=utf-8\r\n" +
                "\r\n" +
                bodyText;

            var encoded = Convert.ToBase64String(Encoding.UTF8.GetBytes(rawMessage))
                .Replace('+', '-')
                .Replace('/', '_')
                .TrimEnd('=');

            using var req = new HttpRequestMessage(HttpMethod.Post, "https://gmail.googleapis.com/gmail/v1/users/me/messages/send");
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
            req.Content = new StringContent(JsonSerializer.Serialize(new { raw = encoded }), Encoding.UTF8, "application/json");

            var resp = await _httpClient.SendAsync(req, ct);
            if (!resp.IsSuccessStatusCode)
            {
                var err = await resp.Content.ReadAsStringAsync(ct);
                _logger.LogWarning("GmailEmailService failed ({StatusCode}) sending to {ToEmail}: {Error}", (int)resp.StatusCode, toEmail, err);
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "GmailEmailService failed sending to {ToEmail}.", toEmail);
        }
    }

    private async Task<string?> GetAccessTokenAsync(CancellationToken ct)
    {
        var refreshToken = _configuration["Gmail:RefreshToken"] ?? _configuration["GoogleMeet:RefreshToken"];
        var clientId = _configuration["Gmail:ClientId"] ?? _configuration["GoogleMeet:ClientId"];
        var clientSecret = _configuration["Gmail:ClientSecret"] ?? _configuration["GoogleMeet:ClientSecret"];

        if (string.IsNullOrWhiteSpace(refreshToken) || string.IsNullOrWhiteSpace(clientId) || string.IsNullOrWhiteSpace(clientSecret))
            return null;

        using var tokenReq = new HttpRequestMessage(HttpMethod.Post, "https://oauth2.googleapis.com/token")
        {
            Content = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["client_id"] = clientId,
                ["client_secret"] = clientSecret,
                ["refresh_token"] = refreshToken,
                ["grant_type"] = "refresh_token",
            }),
        };

        var tokenResp = await _httpClient.SendAsync(tokenReq, ct);
        if (!tokenResp.IsSuccessStatusCode) return null;

        var json = await tokenResp.Content.ReadAsStringAsync(ct);
        return JsonNode.Parse(json)?["access_token"]?.GetValue<string>();
    }
}
