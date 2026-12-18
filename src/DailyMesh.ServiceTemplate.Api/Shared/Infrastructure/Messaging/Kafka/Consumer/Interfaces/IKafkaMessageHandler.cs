namespace DailyMesh.ServiceTemplate.Api.Shared.Infrastructure.Messaging.Kafka.Consumer.Interfaces;

public interface IKafkaMessageHandler<TMessage>
{
    Task HandleAsync(TMessage message, KafkaMessageContext context, CancellationToken token);
}