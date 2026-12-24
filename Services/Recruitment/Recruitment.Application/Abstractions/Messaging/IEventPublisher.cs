namespace Recruitment.Application.Abstractions.Messaging;

public interface IEventPublisher
{
    Task PublishAsync<T>(string topic, T message, CancellationToken ct = default);
}
