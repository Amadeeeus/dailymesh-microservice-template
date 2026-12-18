namespace DailyMesh.ServiceTemplate.Api.Shared.Infrastructure.Messaging.Kafka.Consumer;

public record KafkaMessageContext(string Topic, string? Key, int Partition, long Offset, Guid? MessageId = null);