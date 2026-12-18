using Confluent.Kafka;
using DailyMesh.ServiceTemplate.Api.Shared.Infrastructure.Messaging.Kafka.Producer.Interfaces;
using JsonSerializer = System.Text.Json.JsonSerializer;

namespace DailyMesh.ServiceTemplate.Api.Shared.Infrastructure.Messaging.Kafka.Producer.Implementations;

public class KafkaProducer(IProducer<string, string> producer, ILogger<KafkaProducer> logger) : IKafkaProducer
{
    public async Task ProduceAsync<TMessage>(string topic, string key, TMessage message, CancellationToken token = default)
    {
        var kafkaMessage = new Message<string, string>
        {
            Key = key,
            Value = JsonSerializer.Serialize(message)
        };
        
        var result = await producer.ProduceAsync(topic, kafkaMessage, token);
        
        logger.LogDebug("Message published to {Topic}" + "Partition: {Partition}, Offset: {Offset}", result.Topic, result.Partition, result.Offset);
    }

    public async Task ProduceRawAsync(string topic, string key, string payload,
        CancellationToken token = default, Guid? messageId = null)
    {
        var kafkaMessage = new Message<string, string>
        {
            Key = key,
            Value = payload,
        };

        if (messageId is { } id)
        {
            kafkaMessage.Headers = new Headers()
            {
                {"MessageId", id.ToByteArray()}
            };
        }

        var result = await producer.ProduceAsync(topic, kafkaMessage, token);

        logger.LogDebug("Message published to {Topic}" + "Partition: {Partition}, Offset: {Offset}", result.Topic,
            result.Partition, result.Offset);
    }
}