namespace DailyMesh.ServiceTemplate.Api.Shared.Messaging.Kafka.Consumer;

public record KafkaMessageContext(string Topic, string? Key, int Partition, long Offset, Guid? MessageId = null);