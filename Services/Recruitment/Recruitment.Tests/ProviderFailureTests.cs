using System.Net;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Recruitment.Application.Abstractions.External;
using Recruitment.Infrastructure.External;
using Xunit;

namespace Recruitment.Tests;

public sealed class ProviderFailureTests
{
    private sealed class Handler(string mode) : HttpMessageHandler
    {
        public int Calls;
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            Calls++;
            if (mode == "network") throw new HttpRequestException("secret provider diagnostics");
            if (mode == "timeout") throw new TaskCanceledException();
            return Task.FromResult(new HttpResponseMessage(mode == "error" ? HttpStatusCode.Unauthorized : HttpStatusCode.OK)
            { Content = new StringContent(mode switch {
                "valid" => "{\"envelopeId\":\"provider-id\",\"conferenceData\":{\"entryPoints\":[{\"entryPointType\":\"video\",\"uri\":\"https://meet.google.com/abc-defg-hij\"}]}}",
                "malformed" => "not json", _ => "{}" }) });
        }
    }

    [Theory]
    [InlineData(false, "missing", 503)]
    [InlineData(true, "missing", 503)]
    [InlineData(false, "error", 502)]
    [InlineData(true, "error", 502)]
    [InlineData(false, "network", 502)]
    [InlineData(true, "network", 502)]
    [InlineData(false, "timeout", 504)]
    [InlineData(true, "timeout", 504)]
    [InlineData(false, "malformed", 502)]
    [InlineData(true, "malformed", 502)]
    [InlineData(false, "empty", 502)]
    [InlineData(true, "empty", 502)]
    public async Task Failures_never_return_fabricated_success(bool google, string mode, int status)
    {
        var handler = new Handler(mode);
        using var client = new HttpClient(handler);
        var error = await Assert.ThrowsAsync<IntegrationException>(() => Call(google, mode != "missing", client));
        Assert.Equal(status, error.StatusCode);
        Assert.DoesNotContain("secret", error.Message);
        Assert.Equal(mode == "missing" ? 0 : 1, handler.Calls);
    }

    [Theory]
    [InlineData(false, "provider-id")]
    [InlineData(true, "https://meet.google.com/abc-defg-hij")]
    public async Task Success_returns_only_provider_result(bool google, string expected)
    {
        using var client = new HttpClient(new Handler("valid"));
        Assert.Equal(expected, await Call(google, true, client));
    }

    private static Task<string> Call(bool google, bool configured, HttpClient client)
    {
        var config = new ConfigurationBuilder().AddInMemoryCollection(configured ? new Dictionary<string,string?>
        { ["DocuSign:AccessToken"] = "test", ["DocuSign:AccountId"] = "account", ["DocuSign:BasePath"] = "https://example.com/restapi", ["GoogleMeet:AccessToken"] = "test" } : []).Build();
        return google
            ? new GoogleMeetService(client, config, NullLogger<GoogleMeetService>.Instance).CreateMeetingSpaceAsync("Interview", DateTimeOffset.UtcNow, "interviewer@example.com")
            : new DocuSignService(client, config, NullLogger<DocuSignService>.Instance).SendOfferEnvelopeAsync("candidate@example.com", "Candidate", [], "Offer");
    }
}
