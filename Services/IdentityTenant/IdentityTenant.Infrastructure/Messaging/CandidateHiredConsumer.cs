using System.Text.Json;
using Confluent.Kafka;
using Kafka;
using Messaging.Events;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace IdentityTenant.Infrastructure.Messaging;

public sealed class CandidateHiredConsumer(
    IOptions<KafkaOptions> options,
    IServiceScopeFactory scopes,
    ILogger<CandidateHiredConsumer> logger) : BackgroundService
{
    private const string Group = "identitytenant-candidate-hired";
    private const string Topic = "talentgrid.candidate.hired";

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await Task.Yield();
        var bootstrap = options.Value?.BootstrapServers;
        if (string.IsNullOrWhiteSpace(bootstrap) ||
            bootstrap.Equals("disabled", StringComparison.OrdinalIgnoreCase) ||
            bootstrap.Equals("none", StringComparison.OrdinalIgnoreCase))
        {
            logger.LogInformation("Kafka is disabled. Skipping CandidateHiredConsumer.");
            return;
        }

        var config = new ConsumerConfig
        {
            BootstrapServers = bootstrap,
            GroupId = Group,
            EnableAutoCommit = false,
            EnableAutoOffsetStore = false,
            AutoOffsetReset = AutoOffsetReset.Earliest,
            EnablePartitionEof = false
        };

        using var consumer = new ConsumerBuilder<Ignore, string>(config).Build();
        consumer.Subscribe(Topic);

        try
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                ConsumeResult<Ignore, string>? record = null;
                try
                {
                    record = consumer.Consume(stoppingToken);
                }
                catch (ConsumeException ex)
                {
                    logger.LogWarning(ex, "Kafka consume failed for {Topic}", Topic);
                    await Task.Delay(TimeSpan.FromSeconds(2), stoppingToken);
                    continue;
                }

                if (record == null) continue;

                try
                {
                    var hiredEvent = JsonSerializer.Deserialize<CandidateHiredEvent>(
                        record.Message?.Value ?? throw new InvalidOperationException("Empty hiring record."),
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    if (hiredEvent == null) throw new InvalidOperationException("Empty hiring event.");
                    await using var scope = scopes.CreateAsyncScope();
                    await scope.ServiceProvider.GetRequiredService<CandidateHiredProcessor>().ProcessAsync(hiredEvent, stoppingToken);
                    // A failed commit is safe: the inbox makes redelivery a no-op.
                    consumer.Commit(record);
                }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested) { throw; }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Hiring event processing failed at {Partition}/{Offset}; retrying without committing.",
                        record.Partition, record.Offset);
                    // Re-read the failed record, rather than allowing a later commit to skip it.
                    consumer.Seek(record.TopicPartitionOffset);
                    await Task.Delay(TimeSpan.FromSeconds(2), stoppingToken);
                }
            }
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            // Graceful shutdown
        }
        finally
        {
            consumer.Close();
        }
    }

}
