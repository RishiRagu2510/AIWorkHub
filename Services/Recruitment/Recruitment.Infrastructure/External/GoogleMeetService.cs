using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Recruitment.Application.Abstractions.External;

namespace Recruitment.Infrastructure.External;

public class GoogleMeetService : IGoogleMeetService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;
    private readonly ILogger<GoogleMeetService> _logger;

    public GoogleMeetService(HttpClient httpClient, IConfiguration configuration, ILogger<GoogleMeetService> logger)
    {
        _httpClient = httpClient;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<string> CreateMeetingSpaceAsync(
        string summary,
        DateTimeOffset scheduledAt,
        string interviewerEmail,
        string? candidateEmail = null,
        CancellationToken ct = default)
    {
        var accessToken = await GetAccessTokenAsync(ct);

        if (string.IsNullOrWhiteSpace(accessToken))
            throw new IntegrationException("Google Meet requires GoogleMeet:AccessToken.", 503);

        if (!string.IsNullOrWhiteSpace(accessToken))
        {
            var attendees = new List<object>
            {
                new { email = interviewerEmail }
            };

            if (!string.IsNullOrWhiteSpace(candidateEmail))
            {
                attendees.Add(new { email = candidateEmail });
            }

            var payload = new
            {
                summary = $"AIWorkHub Interview: {summary}",
                description = $"Interview scheduled via AIWorkHub Recruitment Platform with {interviewerEmail}.",
                start = new { dateTime = scheduledAt.ToString("o") },
                end = new { dateTime = scheduledAt.AddHours(1).ToString("o") },
                attendees = attendees,
                conferenceData = new
                {
                    createRequest = new
                    {
                        requestId = $"aiworkhub_{Guid.NewGuid():N}",
                        conferenceSolutionKey = new
                        {
                            type = "hangoutsMeet"
                        }
                    }
                }
            };

            using var req = new HttpRequestMessage(HttpMethod.Post, "https://www.googleapis.com/calendar/v3/calendars/primary/events?conferenceDataVersion=1");
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
            req.Content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");

            return await ProviderRequest.SendAsync(_httpClient, req, "Google Meet", json =>
            {
                var entries = json?["conferenceData"]?["entryPoints"]?.AsArray();
                var url = entries?.FirstOrDefault(e => e?["entryPointType"]?.GetValue<string>() == "video")?["uri"]?.GetValue<string>();
                return Uri.TryCreate(url, UriKind.Absolute, out var uri) && uri.Scheme == "https" && uri.Host == "meet.google.com" ? url : null;
            }, ct);
        }
        throw new IntegrationException("Google Meet is not configured.", 503);
    }

    private async Task<string?> GetAccessTokenAsync(CancellationToken ct)
    {
        var refreshToken = _configuration["GoogleMeet:RefreshToken"];
        var clientId = _configuration["GoogleMeet:ClientId"];
        var clientSecret = _configuration["GoogleMeet:ClientSecret"];

        if (!string.IsNullOrWhiteSpace(refreshToken) &&
            !string.IsNullOrWhiteSpace(clientId) &&
            !string.IsNullOrWhiteSpace(clientSecret))
        {
            using var tokenReq = new HttpRequestMessage(HttpMethod.Post, "https://oauth2.googleapis.com/token")
            {
                Content = new FormUrlEncodedContent(new Dictionary<string, string>
                {
                    ["client_id"] = clientId,
                    ["client_secret"] = clientSecret,
                    ["refresh_token"] = refreshToken,
                    ["grant_type"] = "refresh_token"
                })
            };

            var tokenResp = await _httpClient.SendAsync(tokenReq, ct);
            if (tokenResp.IsSuccessStatusCode)
            {
                var tokenJson = await tokenResp.Content.ReadAsStringAsync(ct);
                var tokenNode = JsonNode.Parse(tokenJson);
                var freshToken = tokenNode?["access_token"]?.GetValue<string>();
                if (!string.IsNullOrWhiteSpace(freshToken))
                {
                    return freshToken;
                }
            }

            _logger.LogWarning("Failed to refresh Google Meet OAuth token (status {StatusCode}); falling back to AccessToken.", (int)tokenResp.StatusCode);
        }

        return _configuration["GoogleMeet:AccessToken"];
    }
}
