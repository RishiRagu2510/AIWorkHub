using System.Net;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Recruitment.Infrastructure.AI;
using Xunit;

namespace Recruitment.Tests;

public sealed class ResumeParsingTests
{
    private sealed class Handler(Func<HttpRequestMessage, HttpResponseMessage> respond) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct) => Task.FromResult(respond(request));
    }
    private static GeminiRecruitmentAiService Service(Func<HttpRequestMessage, HttpResponseMessage> respond) => new(
        new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?> { ["AI:ApiKey"] = "test-key", ["AI:Model"] = "test-model" }).Build(),
        new HttpClient(new Handler(respond)));
    private static HttpResponseMessage Response(string profile) => new(HttpStatusCode.OK) {
        Content = new StringContent(JsonSerializer.Serialize(new { candidates = new[] { new { content = new { parts = new[] { new { text = profile } } } } } }), Encoding.UTF8, "application/json")
    };
    [Fact]
    public async Task UsesConfiguredModelAndHeaderAndReturnsProfile()
    {
        var service = Service(request => {
            Assert.Contains("test-model:generateContent", request.RequestUri!.ToString());
            Assert.DoesNotContain("test-key", request.RequestUri.ToString());
            Assert.Equal("test-key", request.Headers.GetValues("x-goog-api-key").Single());
            return Response("{\"firstName\":\"Alex\",\"email\":\"alex@example.com\"}");
        });
        using var profile = JsonDocument.Parse(await service.ParseResumeAsync("Alex, alex@example.com"));
        Assert.Equal("Alex", profile.RootElement.GetProperty("firstName").GetString());
    }
    [Fact]
    public async Task UpstreamFailureDoesNotFabricateProfile()
    {
        var service = Service(_ => new HttpResponseMessage(HttpStatusCode.NotFound));
        var error = await Assert.ThrowsAsync<ResumeParsingException>(() => service.ParseResumeAsync("Resume"));
        Assert.Contains("404", error.Message);
        Assert.Equal(502, error.StatusCode);
    }
    [Theory]
    [InlineData("not json")]
    [InlineData("[]")]
    public async Task InvalidProfileIsRejected(string profile)
    {
        var service = Service(_ => Response(profile));
        await Assert.ThrowsAsync<ResumeParsingException>(() => service.ParseResumeAsync("Resume"));
    }
    [Fact]
    public async Task EmptyResumeDoesNotCallProvider()
    {
        var service = Service(_ => throw new Exception("Must not call provider"));
        await Assert.ThrowsAsync<ArgumentException>(() => service.ParseResumeAsync(" "));
    }
}
