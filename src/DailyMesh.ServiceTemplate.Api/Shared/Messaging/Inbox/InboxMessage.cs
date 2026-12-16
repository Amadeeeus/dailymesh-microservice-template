namespace DailyMesh.ServiceTemplate.Api.Shared.Messaging.Inbox;

public class InboxMessage
{
    public Guid MessageId { get; set; }
    
    public string ConsumerGroup { get; set; } = string.Empty;
    
    public DateTimeOffset ProcessedAt { get; set; }
}