using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Recruitment.Application.Abstractions.External;

namespace Recruitment.Infrastructure.External;

public class DocuSignService : IDocuSignService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;
    private readonly ILogger<DocuSignService> _logger;
    private string? _cachedAccessToken;
    private DateTimeOffset _tokenExpiresAt = DateTimeOffset.MinValue;

    public DocuSignService(HttpClient httpClient, IConfiguration configuration, ILogger<DocuSignService> logger)
    {
        _httpClient = httpClient;
        _configuration = configuration;
        _logger = logger;
    }

    private async Task<string?> ResolveAccessTokenAsync(string? basePath, CancellationToken ct)
    {
        if (!string.IsNullOrWhiteSpace(_cachedAccessToken) && DateTimeOffset.UtcNow < _tokenExpiresAt.AddMinutes(-2))
            return _cachedAccessToken;

        var refreshToken = _configuration["DocuSign:RefreshToken"];
        var clientId = _configuration["DocuSign:ClientId"];
        var clientSecret = _configuration["DocuSign:ClientSecret"];

        if (!string.IsNullOrWhiteSpace(refreshToken) &&
            !string.IsNullOrWhiteSpace(clientId) &&
            !string.IsNullOrWhiteSpace(clientSecret))
        {
            var isDemo = basePath?.Contains("demo.docusign.net", StringComparison.OrdinalIgnoreCase) == true;
            var tokenUrl = isDemo ? "https://account-d.docusign.com/oauth/token" : "https://account.docusign.com/oauth/token";

            using var tokenReq = new HttpRequestMessage(HttpMethod.Post, tokenUrl);
            var basic = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{clientId}:{clientSecret}"));
            tokenReq.Headers.Authorization = new AuthenticationHeaderValue("Basic", basic);
            tokenReq.Content = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["grant_type"] = "refresh_token",
                ["refresh_token"] = refreshToken
            });

            using var tokenRes = await _httpClient.SendAsync(tokenReq, ct);
            if (tokenRes.IsSuccessStatusCode)
            {
                var body = await tokenRes.Content.ReadAsStringAsync(ct);
                var json = JsonNode.Parse(body);
                var freshToken = json?["access_token"]?.GetValue<string>();
                var expiresIn = json?["expires_in"]?.GetValue<int>() ?? 28800;
                if (!string.IsNullOrWhiteSpace(freshToken))
                {
                    _cachedAccessToken = freshToken;
                    _tokenExpiresAt = DateTimeOffset.UtcNow.AddSeconds(expiresIn);
                    return _cachedAccessToken;
                }
            }
            else
            {
                _logger.LogWarning("DocuSign token refresh failed with status {StatusCode}", tokenRes.StatusCode);
            }
        }

        return _configuration["DocuSign:AccessToken"];
    }

    public async Task<string> GetEnvelopeStatusAsync(string envelopeId, CancellationToken ct = default)
    {
        var basePath = _configuration["DocuSign:BasePath"];
        var accountId = _configuration["DocuSign:AccountId"];
        var token = await ResolveAccessTokenAsync(basePath, ct);
        if (string.IsNullOrWhiteSpace(token) || string.IsNullOrWhiteSpace(accountId) ||
            !Uri.TryCreate(basePath, UriKind.Absolute, out var endpoint) || endpoint.Scheme != "https")
            throw new IntegrationException("DocuSign signature verification is not configured.", 503);
        using var request = new HttpRequestMessage(HttpMethod.Get,
            $"{basePath.TrimEnd('/')}/v2.1/accounts/{Uri.EscapeDataString(accountId)}/envelopes/{Uri.EscapeDataString(envelopeId)}");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return await ProviderRequest.SendAsync(_httpClient, request, "DocuSign",
            json => json?["status"]?.GetValue<string>(), ct);
    }

    public async Task<string> SendOfferEnvelopeAsync(
        string candidateEmail,
        string candidateName,
        byte[] offerPdfBytes,
        string documentTitle,
        CancellationToken ct = default)
    {
        var basePath = _configuration["DocuSign:BasePath"];
        var accountId = _configuration["DocuSign:AccountId"];
        var accessToken = await ResolveAccessTokenAsync(basePath, ct);

        if (string.IsNullOrWhiteSpace(accessToken) || string.IsNullOrWhiteSpace(accountId) ||
            !Uri.TryCreate(basePath, UriKind.Absolute, out var endpoint) || endpoint.Scheme != "https")
            throw new IntegrationException("DocuSign requires AccessToken, AccountId and an HTTPS BasePath.", 503);

        var base64Doc = Convert.ToBase64String(offerPdfBytes);

        var webhookUrl = _configuration["DocuSign:WebhookUrl"];
        var validWebhook = Uri.TryCreate(webhookUrl, UriKind.Absolute, out var callback) && callback.Scheme == "https";
        var payload = new
        {
            eventNotification = validWebhook ? new {
                url = webhookUrl,
                requireAcknowledgment = "true",
                loggingEnabled = "true",
                envelopeEvents = new[] { new { envelopeEventStatusCode = "completed" } },
                eventData = new { version = "restv2.1", format = "json", includeData = new[] { "recipients" } }
            } : null,
            emailSubject = $"AIWorkHub Official Employment Offer - {candidateName}",
            status = "sent",
            documents = new[]
            {
                new
                {
                    documentBase64 = base64Doc,
                    name = $"{documentTitle}.pdf",
                    fileExtension = "pdf",
                    documentId = "1"
                }
            },
            recipients = new
            {
                signers = new[]
                {
                    new
                    {
                        email = candidateEmail,
                        name = candidateName,
                        recipientId = "1",
                        routingOrder = "1",
                        tabs = new
                        {
                            signHereTabs = new[]
                            {
                                new
                                {
                                    anchorString = "Candidate Signature",
                                    anchorUnits = "pixels",
                                    anchorYOffset = "-30"
                                }
                            }
                        }
                    }
                }
            }
        };

        // If credentials are configured, execute real DocuSign REST API call
        if (!string.IsNullOrWhiteSpace(accessToken) && !string.IsNullOrWhiteSpace(accountId))
        {
            var requestUri = $"{basePath.TrimEnd('/')}/v2.1/accounts/{accountId}/envelopes";
            using var req = new HttpRequestMessage(HttpMethod.Post, requestUri);
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
            req.Content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");

            return await ProviderRequest.SendAsync(_httpClient, req, "DocuSign",
                json => json?["envelopeId"]?.GetValue<string>(), ct);
        }
        throw new IntegrationException("DocuSign is not configured.", 503);
    }
}
