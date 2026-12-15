namespace DailyMesh.ServiceTemplate.Api.Shared.Messaging.Kafka.Consumer.Interfaces;

public interface IKafkaMessageHandler<TMessage>
{
    Task HandleAsync(TMessage message, KafkaMessageContext context, CancellationToken token);
}