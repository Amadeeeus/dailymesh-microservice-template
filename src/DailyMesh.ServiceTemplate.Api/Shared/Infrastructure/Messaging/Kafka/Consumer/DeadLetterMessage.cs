namespace DailyMesh.ServiceTemplate.Api.Shared.Infrastructure.Messaging.Kafka.Consumer;

public record DeadLetterMessage(string OriginalTopic, string ConsumerGroup, string? Key,string? Payload, int Partition, long Offset, string ExceptionType, DateTimeOffset Timestamp);