namespace DailyMesh.ServiceTemplate.Api.Shared.Infrastructure.Messaging.Outbox;

public class OutboxMessage
{
    public Guid MessageId { get; set; } = Guid.NewGuid();
    
    public string Topic { get; set; } = string.Empty;
    
    public string Key { get; set; } = string.Empty;
    
    public string Payload { get; set; } = string.Empty;
    
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    
    public DateTimeOffset? ProcessedAt { get; set; }
}