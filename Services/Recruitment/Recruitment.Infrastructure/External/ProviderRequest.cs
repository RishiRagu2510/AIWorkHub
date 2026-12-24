using System.Text.Json.Nodes;
using Recruitment.Application.Abstractions.External;

namespace Recruitment.Infrastructure.External;

internal static class ProviderRequest
{
    public static async Task<string> SendAsync(HttpClient client, HttpRequestMessage request, string provider,
        Func<JsonNode?, string?> select, CancellationToken ct)
    {
        try
        {
            using var response = await client.SendAsync(request, ct);
            if (!response.IsSuccessStatusCode)
                throw new IntegrationException($"{provider} rejected the request (HTTP {(int)response.StatusCode}).", 502);
            var result = select(JsonNode.Parse(await response.Content.ReadAsStringAsync(ct)));
            if (string.IsNullOrWhiteSpace(result))
                throw new IntegrationException($"{provider} did not return a confirmed result.", 502);
            return result;
        }
        catch (OperationCanceledException) when (!ct.IsCancellationRequested)
        { throw new IntegrationException($"{provider} timed out; the operation outcome is unknown.", 504); }
        catch (HttpRequestException)
        { throw new IntegrationException($"{provider} could not be reached; the operation outcome is unknown.", 502); }
        catch (Exception ex) when (ex is System.Text.Json.JsonException or InvalidOperationException or ArgumentException)
        { throw new IntegrationException($"{provider} returned an invalid response.", 502); }
    }
}
