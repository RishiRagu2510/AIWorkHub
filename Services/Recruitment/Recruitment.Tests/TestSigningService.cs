using Recruitment.Application.Abstractions.External;
namespace Recruitment.Tests;
internal sealed class TestSigningService : IDocuSignService
{
    public Task<string> GetEnvelopeStatusAsync(string id, CancellationToken ct = default) => Task.FromResult("completed");
    public Task<string> SendOfferEnvelopeAsync(string email, string name, byte[] pdf, string title, CancellationToken ct = default) => Task.FromResult("test-envelope");
}
