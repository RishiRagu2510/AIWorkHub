using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Authentication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;
using Recruitment.Contracts;
using Recruitment.Domain.Entities;
using Recruitment.Infrastructure.Persistence;
using TenantContext;
using Xunit;

namespace Recruitment.Tests;

public sealed class RecruitmentSecurityTests
{
    private sealed class Factory : WebApplicationFactory<Program>
    {
        private readonly string _database = Guid.NewGuid().ToString();
        private readonly InMemoryDatabaseRoot _root = new();
        public const string Key = "test-only-recruitment-signing-key-at-least-32-bytes";
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Testing");
            builder.UseSetting("Jwt:Issuer", "recruitment-tests");
            builder.UseSetting("Jwt:Audience", "recruitment-tests");
            builder.UseSetting("Jwt:SigningKey", Key);
            builder.UseSetting("Kafka:BootstrapServers", "disabled");
            builder.ConfigureAppConfiguration((_, config) => config.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Issuer"] = "recruitment-tests", ["Jwt:Audience"] = "recruitment-tests",
                ["Jwt:SigningKey"] = Key, ["Kafka:BootstrapServers"] = "disabled"
            }));
            builder.ConfigureServices(services =>
            {
                services.RemoveAll<IHostedService>();
                services.RemoveAll<Recruitment.Application.Abstractions.External.IDocuSignService>();
                services.AddSingleton<Recruitment.Application.Abstractions.External.IDocuSignService, TestSigningService>();
                services.RemoveAll<DbContextOptions<RecruitmentDbContext>>();
                services.RemoveAll<IDbContextOptionsConfiguration<RecruitmentDbContext>>();
                services.AddDbContext<RecruitmentDbContext>(options => options.UseInMemoryDatabase(_database, _root));
            });
        }

        public HttpClient Client(long? tenant = null, string? permission = null, bool role = true, string roleName = "Talent Acquisition")
        {
            var client = CreateClient(new WebApplicationFactoryClientOptions { BaseAddress = new Uri("https://localhost") });
            if (tenant == null) return client;
            var claims = new List<Claim> { new(AiWorkHubClaimTypes.UserId, "42"), new(AiWorkHubClaimTypes.TenantId, tenant.ToString()!) };
            if (role) claims.Add(new(AiWorkHubClaimTypes.Role, roleName));
            if (permission != null) claims.Add(new(AiWorkHubClaimTypes.Permission, permission));
            var token = new JwtSecurityToken("recruitment-tests", "recruitment-tests", claims,
                expires: DateTime.UtcNow.AddMinutes(5), signingCredentials: new SigningCredentials(
                    new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Key)), SecurityAlgorithms.HmacSha256));
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", new JwtSecurityTokenHandler().WriteToken(token));
            return client;
        }
    }

    [Theory]
    [InlineData("GET", "/api/v1/analytics/overview")]
    [InlineData("GET", "/api/v1/jobs")]
    [InlineData("POST", "/api/v1/bench/search")]
    [InlineData("GET", "/api/v1/demands")]
    [InlineData("POST", "/api/v1/demands")]
    [InlineData("POST", "/api/v1/demands/1/approve")]
    [InlineData("DELETE", "/api/v1/demands/1")]
    [InlineData("GET", "/api/v1/candidates")]
    [InlineData("POST", "/api/v1/candidates/resume")]
    [InlineData("GET", "/api/v1/offers/1")]
    [InlineData("GET", "/api/v1/offers/1/pdf")]
    [InlineData("POST", "/api/v1/offers/1/accept")]
    [InlineData("POST", "/api/v1/applications")]
    [InlineData("POST", "/api/v1/interviews/schedule")]
    [InlineData("POST", "/api/v1/workforce/hris/import")]
    public async Task Anonymous_requests_are_challenged_before_processing(string method, string path)
    {
        await using var factory = new Factory();
        using var client = factory.Client();
        var response = await client.SendAsync(new HttpRequestMessage(new HttpMethod(method), path));
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Theory]
    [InlineData(0, true)]
    [InlineData(-1, true)]
    [InlineData(1, false)]
    public async Task Invalid_tenant_or_missing_recruitment_permission_is_forbidden(long tenant, bool role)
    {
        await using var factory = new Factory();
        using var client = factory.Client(tenant, role: role);
        Assert.Equal(HttpStatusCode.Forbidden, (await client.GetAsync("/api/v1/candidates")).StatusCode);
    }

    [Fact]
    public async Task Read_permission_cannot_mutate_or_approve()
    {
        await using var factory = new Factory();
        using var client = factory.Client(1, "DEMAND_READ", role: false);
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/api/v1/candidates")).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await client.PostAsJsonAsync("/api/v1/candidates", new CreateCandidateRequest("A", "B", "a@example.com"))).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await client.PostAsJsonAsync("/api/v1/demands/1/approve", new { })).StatusCode);
    }

    [Fact]
    public async Task Tenants_cannot_read_update_delete_or_link_each_others_records()
    {
        await using var factory = new Factory();
        using var a = factory.Client(11);
        using var b = factory.Client(22);
        var created = await a.PostAsJsonAsync("/api/v1/candidates", new CreateCandidateRequest("Private", "Candidate", "same@example.com"));
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var candidate = (await created.Content.ReadFromJsonAsync<CandidateResponse>())!;
        var demandResult = await a.PostAsJsonAsync("/api/v1/demands", new CreateDemandRequest("Private demand", "Description", null, null, Skills: [new("C#")]));
        Assert.Equal(HttpStatusCode.Created, demandResult.StatusCode);
        var demand = (await demandResult.Content.ReadFromJsonAsync<DemandResponse>())!;
        var applicationResult = await a.PostAsJsonAsync("/api/v1/applications", new { CandidateId = candidate.Id, DemandId = demand.Id });
        Assert.Equal(HttpStatusCode.Created, applicationResult.StatusCode);
        var application = (await applicationResult.Content.ReadFromJsonAsync<ApplicationResponse>())!;
        var offerResult = await a.PostAsJsonAsync("/api/v1/offers", new CreateOfferRequest(application.Id, 1000, "USD", "Engineer", DateOnly.FromDateTime(DateTime.UtcNow.AddDays(30))));
        Assert.Equal(HttpStatusCode.Created, offerResult.StatusCode);
        var offer = (await offerResult.Content.ReadFromJsonAsync<OfferResponse>())!;
        Assert.Equal(HttpStatusCode.NotFound, (await b.GetAsync($"/api/v1/offers/{offer.Id}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await b.GetAsync($"/api/v1/offers/{offer.Id}/pdf")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await b.PostAsJsonAsync($"/api/v1/offers/{offer.Id}/accept", new { })).StatusCode);
        Assert.Empty((await b.GetFromJsonAsync<List<ApplicationResponse>>($"/api/v1/applications/demand/{demand.Id}"))!);
        Assert.Equal(0, (await b.GetFromJsonAsync<PlatformOverviewAnalyticsResponse>("/api/v1/analytics/overview"))!.Demands.TotalDemands);
        Assert.Equal(HttpStatusCode.OK, (await a.GetAsync($"/api/v1/candidates/{candidate.Id}")).StatusCode);
        b.DefaultRequestHeaders.Add("X-Tenant-Id", "11");
        Assert.Equal(HttpStatusCode.NotFound, (await b.GetAsync($"/api/v1/candidates/{candidate.Id}")).StatusCode);
        Assert.Empty((await b.GetFromJsonAsync<List<CandidateResponse>>("/api/v1/candidates"))!);
        Assert.Equal(HttpStatusCode.NotFound, (await b.GetAsync($"/api/v1/demands/{demand.Id}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await b.DeleteAsync($"/api/v1/demands/{demand.Id}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await b.PostAsJsonAsync($"/api/v1/demands/{demand.Id}/submit", new { })).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await b.PostAsJsonAsync("/api/v1/applications", new { CandidateId = candidate.Id, DemandId = demand.Id })).StatusCode);
        var own = await b.PostAsJsonAsync("/api/v1/candidates", new CreateCandidateRequest("Own", "Candidate", "same@example.com"));
        Assert.Equal(HttpStatusCode.Created, own.StatusCode);
        Assert.NotEqual(candidate.Id, (await own.Content.ReadFromJsonAsync<CandidateResponse>())!.Id);
        Assert.Equal("Private", (await a.GetFromJsonAsync<CandidateResponse>($"/api/v1/candidates/{candidate.Id}"))!.FirstName);
        Assert.Equal(HttpStatusCode.OK, (await a.PostAsJsonAsync($"/api/v1/demands/{demand.Id}/submit", new { })).StatusCode);
        var approval = await a.PostAsJsonAsync($"/api/v1/demands/{demand.Id}/approve", new { });
        Assert.Equal(HttpStatusCode.OK, approval.StatusCode);
        Assert.Equal(42, (await approval.Content.ReadFromJsonAsync<DemandResponse>())!.ApprovedById);
        Assert.Equal(HttpStatusCode.Conflict, (await a.PostAsJsonAsync($"/api/v1/offers/{offer.Id}/send", new { })).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await a.PostAsJsonAsync($"/api/v1/offers/{offer.Id}/submit", new { })).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await a.PostAsJsonAsync($"/api/v1/offers/{offer.Id}/approve", new { })).StatusCode);
        using var portfolio = factory.Client(11, roleName: "PORTFOLIO_MANAGER");
        using var foreignPortfolio = factory.Client(22, roleName: "PORTFOLIO_MANAGER");
        Assert.Empty((await foreignPortfolio.GetFromJsonAsync<List<OfferReviewResponse>>("/api/v1/offers/review-queue"))!);
        Assert.Equal(HttpStatusCode.NotFound, (await foreignPortfolio.PostAsJsonAsync($"/api/v1/offers/{offer.Id}/approve", new { })).StatusCode);
        Assert.Single((await portfolio.GetFromJsonAsync<List<OfferReviewResponse>>("/api/v1/offers/review-queue"))!);
        Assert.Equal(HttpStatusCode.OK, (await portfolio.PostAsJsonAsync($"/api/v1/offers/{offer.Id}/approve", new { })).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await a.PostAsJsonAsync($"/api/v1/offers/{offer.Id}/accept", new { })).StatusCode);
        using var scope = factory.Services.CreateScope();
        scope.ServiceProvider.GetRequiredService<TenantContext.TenantContext>().Set(42, 11, []);
        var outbox = await scope.ServiceProvider.GetRequiredService<RecruitmentDbContext>().HiringOutbox.SingleAsync();
        Assert.Equal(11, System.Text.Json.JsonSerializer.Deserialize<Messaging.Events.CandidateHiredEvent>(outbox.Payload)!.TenantId);
        Assert.Null(outbox.PublishedAt);
    }

    [Fact]
    public async Task Context_filters_every_entity_and_rejects_foreign_writes()
    {
        var root = new InMemoryDatabaseRoot();
        var options = new DbContextOptionsBuilder<RecruitmentDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString(), root).Options;
        var tenant = new TenantContext.TenantContext();
        tenant.Set(42, 11, []);
        await using var db = new RecruitmentDbContext(options, tenant);
        var candidate = new Candidate("A", "B", "a@example.com", null, null, null, null, 1);
        db.Add(candidate);
        await db.SaveChangesAsync();
        Assert.Equal(11, candidate.TenantId);
        Assert.All(db.Model.GetEntityTypes(), type => Assert.NotNull(type.GetDeclaredQueryFilters().FirstOrDefault()));
        tenant.Set(42, 22, []);
        candidate.UpdateProfile("changed", null, null, 1);
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => db.SaveChangesAsync());
        db.ChangeTracker.Clear();
        Assert.Empty(await db.Candidates.ToListAsync());
        tenant.Clear();
        Assert.Empty(await db.Candidates.ToListAsync());
        db.Add(new Candidate("C", "D", "b@example.com", null, null, null, null, 1));
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => db.SaveChangesAsync());
    }
}
