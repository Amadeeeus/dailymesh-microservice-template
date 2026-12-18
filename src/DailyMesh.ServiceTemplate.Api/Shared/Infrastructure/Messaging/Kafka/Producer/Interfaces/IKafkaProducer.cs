namespace DailyMesh.ServiceTemplate.Api.Shared.Infrastructure.Messaging.Kafka.Producer.Interfaces;

public interface IKafkaProducer
{
    Task ProduceAsync<TMessage>(string topic, string key, TMessage message, CancellationToken cancellationToken = default);
    
    Task ProduceRawAsync(string topic, string key, string payload, CancellationToken cancellationToken = default, Guid? messageId = null);
}