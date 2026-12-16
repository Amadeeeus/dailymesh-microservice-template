namespace DailyMesh.ServiceTemplate.Api.Shared.Infrastructure.Messaging.Kafka.Consumer;

public class ConsumerOptions
{
    public string Topic { get; set; } = string.Empty;
    
    public string GroupId { get; set; } = string.Empty;
    
    public string DeadLetterTopic { get; set; } = string.Empty;
    
    public int MaxRetryAttempts { get; set; } = 3;
    
    public int RetryDelayMs { get; set; } = 5000;
    
    public int MaxPollIntervalMs { get; set; } = 300000;
}