namespace DailyMesh.ServiceTemplate.Api.Shared.Infrastructure.Messaging.Kafka;

public class KafkaOptions
{
    public const string SectionName = "Kafka";
    
    public string BootstrapServers { get; set; } = string.Empty;
    
    public string ClientId { get; set; } = string.Empty;
    
    public string GroupId { get; set; } = string.Empty;

    public int MessageTimeoutMs { get; set; } = 10000;
}