using Confluent.Kafka;
using DailyMesh.ServiceTemplate.Api.Shared.Messaging.Kafka.Producer.Interfaces;
using Newtonsoft.Json;
using JsonSerializer = System.Text.Json.JsonSerializer;

namespace DailyMesh.ServiceTemplate.Api.Shared.Messaging.Kafka.Producer.Implementations;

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
        
        logger.LogDebug("Message published to {Topic}" + "Partition: {Partition}", result.Topic, result.Partition, result.Message);
    }
}