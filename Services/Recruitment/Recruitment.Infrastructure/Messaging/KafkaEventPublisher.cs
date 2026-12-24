using Kafka;
using Recruitment.Application.Abstractions.Messaging;

namespace Recruitment.Infrastructure.Messaging;

public class KafkaEventPublisher : IEventPublisher
{
    private readonly IKafkaProducer _kafkaProducer;

    public KafkaEventPublisher(IKafkaProducer kafkaProducer)
    {
        _kafkaProducer = kafkaProducer;
    }

    public Task PublishAsync<T>(string topic, T message, CancellationToken ct = default)
    {
        return _kafkaProducer.PublishAsync(topic, message, ct);
    }
}
