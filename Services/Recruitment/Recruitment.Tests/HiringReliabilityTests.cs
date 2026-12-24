using System.Text.Json;
using IdentityTenant.Infrastructure.Messaging;
using IdentityTenant.Infrastructure.Persistence;
using Kafka;
using Messaging.Events;
using Microsoft.EntityFrameworkCore;
using Recruitment.Application.Services;
using Recruitment.Domain.Entities;
using Recruitment.Domain.Enums;
using Recruitment.Infrastructure.Messaging;
using Recruitment.Infrastructure.Persistence;
using Testcontainers.PostgreSql;
using Xunit;

namespace Recruitment.Tests;

public sealed class HiringReliabilityTests : IAsyncLifetime
{
    private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder("pgvector/pgvector:pg17").Build();
    private string _identityConnection = "";

    private RecruitmentDbContext Recruitment()
    {
        var tenant = new TenantContext.TenantContext();
        tenant.Set(42, 1, []);
        return new(new DbContextOptionsBuilder<RecruitmentDbContext>().UseNpgsql(_postgres.GetConnectionString()).Options, tenant);
    }

    private IdentityTenantDbContext Identity() => new(new DbContextOptionsBuilder<IdentityTenantDbContext>().UseNpgsql(_identityConnection).Options);

    public async Task InitializeAsync()
    {
        await _postgres.StartAsync();
        await using var db = Recruitment();
        foreach (var script in new[] { "001_recruitment_schema.sql", "002_tenant_isolation.sql", "003_hiring_outbox.sql" })
            await db.Database.ExecuteSqlRawAsync(await File.ReadAllTextAsync(Path.Combine(AppContext.BaseDirectory, script)));
        await db.Database.ExecuteSqlRawAsync("CREATE DATABASE hiring_identity_tests");
        _identityConnection = new Npgsql.NpgsqlConnectionStringBuilder(_postgres.GetConnectionString()) { Database = "hiring_identity_tests" }.ConnectionString;
        await using var identity = Identity();
        await identity.Database.EnsureCreatedAsync();
        await identity.Database.ExecuteSqlRawAsync(await File.ReadAllTextAsync(Path.Combine(AppContext.BaseDirectory, "029_candidate_hired_inbox.sql")));
        identity.Tenants.Add(new IdentityTenant.Domain.Entities.Tenant("Tenant One", "one"));
        identity.Tenants.Add(new IdentityTenant.Domain.Entities.Tenant("Tenant Two", "two"));
        await identity.SaveChangesAsync();
    }

    public async Task DisposeAsync() => await _postgres.DisposeAsync();

    private async Task<long> SeedOffer()
    {
        await using var db = Recruitment();
        var demand = new Demand("Engineer", "Description", null, null, 1, "Mid", "Remote", EmploymentType.FullTime, DemandPriority.Medium, null);
        var candidate = new Candidate("A", "Candidate", "candidate@example.com", null, null, null, null, 1);
        db.AddRange(demand, candidate); await db.SaveChangesAsync();
        var application = new Recruitment.Domain.Entities.Application(candidate.Id, demand.Id, null);
        db.Add(application); await db.SaveChangesAsync();
        var offer = new Offer(application.Id, 1000, "USD", "Engineer", DateOnly.FromDateTime(DateTime.UtcNow.AddDays(30)), null);
        offer.SubmitForApproval();
        offer.Approve();
        offer.SendOffer("test-envelope");
        db.Add(offer); await db.SaveChangesAsync();
        return offer.Id;
    }

    private async Task Accept(long offerId)
    {
        await using var db = Recruitment();
        await new OfferService(db, null!, new TestSigningService()).AcceptOfferAsync(offerId);
    }

    [Fact]
    public async Task Outbox_insert_failure_rolls_back_hiring_state_and_acceptance_retry_enqueues_once()
    {
        var offerId = await SeedOffer();
        await using var db = Recruitment();
        await db.Database.ExecuteSqlRawAsync("""
            CREATE FUNCTION reject_hiring_outbox() RETURNS trigger LANGUAGE plpgsql AS $$ BEGIN RAISE EXCEPTION 'injected insert failure'; END $$;
            CREATE TRIGGER reject_outbox BEFORE INSERT ON hiring_outbox FOR EACH ROW EXECUTE FUNCTION reject_hiring_outbox();
            """);
        await Assert.ThrowsAsync<DbUpdateException>(() => Accept(offerId));
        Assert.Equal(OfferStatus.Sent, (await db.Offers.SingleAsync()).Status);
        Assert.Equal(ApplicationStage.Applied, (await db.Applications.SingleAsync()).Stage);
        Assert.Equal(DemandStatus.Draft, (await db.Demands.SingleAsync()).Status);
        Assert.Empty(await db.HiringOutbox.ToListAsync());
        await db.Database.ExecuteSqlRawAsync("DROP TRIGGER reject_outbox ON hiring_outbox");
        await Accept(offerId);
        await Accept(offerId);
        db.ChangeTracker.Clear();
        Assert.Equal(OfferStatus.Accepted, (await db.Offers.SingleAsync()).Status);
        Assert.Equal(ApplicationStage.Hired, (await db.Applications.SingleAsync()).Stage);
        Assert.Equal(DemandStatus.Closed, (await db.Demands.SingleAsync()).Status);
        var message = await db.HiringOutbox.SingleAsync();
        var payload = JsonSerializer.Deserialize<CandidateHiredEvent>(message.Payload)!;
        Assert.NotEqual(Guid.Empty, payload.EventId);
        Assert.Equal(message.EventId, payload.EventId);
        Assert.Equal(offerId, payload.OfferId);
        Assert.Equal(1, payload.TenantId);
    }

    private sealed class FlakyProducer : IKafkaProducer
    {
        public readonly List<Guid> Received = [];
        public bool Fail { get; set; } = true;
        public Task PublishAsync<T>(string topic, T message, CancellationToken cancellationToken = default)
        {
            Assert.Equal(HiringOutboxDispatcher.Topic, topic);
            var payload = JsonSerializer.SerializeToElement(message);
            Received.Add(payload.GetProperty("EventId").GetGuid());
            if (Fail) throw new IOException("Simulated acknowledgement loss after broker delivery");
            return Task.CompletedTask;
        }
    }

    [Fact]
    public async Task Publish_failure_is_retried_with_same_event_id_and_disabled_kafka_never_acknowledges()
    {
        await Accept(await SeedOffer());
        await using var db = Recruitment();
        Assert.Equal(0, await new HiringOutboxDispatcher(db, new NoOpKafkaProducer()).DispatchAsync());
        Assert.Null((await db.HiringOutbox.AsNoTracking().SingleAsync()).PublishedAt);
        var producer = new FlakyProducer();
        var dispatcher = new HiringOutboxDispatcher(db, producer);
        Assert.Equal(0, await dispatcher.DispatchAsync());
        var failed = await db.HiringOutbox.AsNoTracking().SingleAsync();
        Assert.Null(failed.PublishedAt);
        Assert.Equal(1, failed.Attempts);
        Assert.NotNull(failed.NextAttemptAt);
        Assert.Null(failed.LeaseId);
        Assert.Equal(OfferStatus.Accepted, (await db.Offers.SingleAsync()).Status);
        // Advance the persisted retry deadline without sleeping.
        await db.Database.ExecuteSqlRawAsync("UPDATE hiring_outbox SET next_attempt_at = NOW() - INTERVAL '1 second'");
        producer.Fail = false;
        Assert.Equal(1, await dispatcher.DispatchAsync());
        Assert.Equal(0, await dispatcher.DispatchAsync());
        Assert.Equal(2, producer.Received.Count);
        Assert.Equal(producer.Received[0], producer.Received[1]);
        Assert.NotNull((await db.HiringOutbox.AsNoTracking().SingleAsync()).PublishedAt);
    }

    private sealed class BlockingProducer : IKafkaProducer
    {
        public TaskCompletionSource Started { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
        public TaskCompletionSource Release { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
        public async Task PublishAsync<T>(string topic, T message, CancellationToken cancellationToken = default)
        {
            Started.TrySetResult();
            await Release.Task.WaitAsync(cancellationToken);
        }
    }

    [Fact]
    public async Task Concurrent_dispatchers_respect_lease_and_expired_crash_lease_is_recoverable()
    {
        await Accept(await SeedOffer());
        await using var first = Recruitment();
        await using var second = Recruitment();
        var blocking = new BlockingProducer();
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(20));
        var running = new HiringOutboxDispatcher(first, blocking).DispatchAsync(timeout.Token);
        try
        {
            await blocking.Started.Task.WaitAsync(timeout.Token);
            Assert.Equal(0, await new HiringOutboxDispatcher(second, new FlakyProducer { Fail = false }).DispatchAsync());
        }
        finally { blocking.Release.TrySetResult(); }
        Assert.Equal(1, await running);
        // Simulate Kafka acknowledged, then process died before persisting the acknowledgment.
        await second.Database.ExecuteSqlRawAsync("UPDATE hiring_outbox SET published_at = NULL, lease_id = gen_random_uuid(), lease_until = NOW() - INTERVAL '1 second'");
        var replay = new FlakyProducer { Fail = false };
        Assert.Equal(1, await new HiringOutboxDispatcher(second, replay).DispatchAsync());
        Assert.Equal((await second.HiringOutbox.SingleAsync()).EventId, Assert.Single(replay.Received));
    }

    private static CandidateHiredEvent Event(Guid id, long tenant = 1) => new()
    {
        EventId = id, TenantId = tenant, CandidateId = 1, OfferId = 1,
        WorkEmail = "Candidate@Example.com", FirstName = "A", LastName = "Candidate"
    };

    private async Task Process(CandidateHiredEvent message)
    {
        await using var db = Identity();
        await new CandidateHiredProcessor(db).ProcessAsync(message);
    }

    [Fact]
    public async Task Concurrent_duplicate_deliveries_and_replay_provision_one_user_per_tenant()
    {
        var message = Event(Guid.NewGuid());
        await Task.WhenAll(Enumerable.Range(0, 6).Select(_ => Process(message)));
        await Process(message); // e.g. crash before committing Kafka offset
        await using var db = Identity();
        Assert.Single(await db.Users.ToListAsync());
        Assert.Equal(1, await db.Database.SqlQueryRaw<int>("SELECT count(*)::int AS \"Value\" FROM candidate_hired_inbox").SingleAsync());
        await Process(Event(Guid.NewGuid())); // distinct event, same normalized email
        Assert.Single(await db.Users.ToListAsync());
        await Process(Event(message.EventId, 2)); // receipt is tenant-qualified
        Assert.Equal(2, await db.Users.CountAsync());
        Assert.All(await db.Users.ToListAsync(), user => Assert.False(user.EmailVerified));
        Assert.Equal(3, await db.Database.SqlQueryRaw<int>("SELECT count(*)::int AS \"Value\" FROM candidate_hired_inbox").SingleAsync());
    }

    [Fact]
    public async Task Consumer_failure_rolls_back_receipt_and_successful_retry_is_not_suppressed()
    {
        var message = Event(Guid.NewGuid());
        await using var db = Identity();
        await db.Database.ExecuteSqlRawAsync("""
            CREATE FUNCTION reject_hired_user() RETURNS trigger LANGUAGE plpgsql AS $$ BEGIN RAISE EXCEPTION 'injected write failure'; END $$;
            CREATE TRIGGER reject_user BEFORE INSERT ON users FOR EACH ROW EXECUTE FUNCTION reject_hired_user();
            """);
        await Assert.ThrowsAsync<Npgsql.PostgresException>(() => Process(message));
        Assert.Empty(await db.Users.ToListAsync());
        Assert.Equal(0, await db.Database.SqlQueryRaw<int>("SELECT count(*)::int AS \"Value\" FROM candidate_hired_inbox").SingleAsync());
        await db.Database.ExecuteSqlRawAsync("DROP TRIGGER reject_user ON users");
        await Process(message);
        await Process(message);
        Assert.Single(await db.Users.ToListAsync());
        Assert.Equal(1, await db.Database.SqlQueryRaw<int>("SELECT count(*)::int AS \"Value\" FROM candidate_hired_inbox").SingleAsync());
    }
}
