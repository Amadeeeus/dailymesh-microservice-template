namespace DailyMesh.ServiceTemplate.Api.Shared.Messaging.Kafka.Producer.Interfaces;

public interface IKafkaProducer
{
    Task ProduceAsync<TMessage>(string topic, string key, TMessage message, CancellationToken cancellationToken = default);
}