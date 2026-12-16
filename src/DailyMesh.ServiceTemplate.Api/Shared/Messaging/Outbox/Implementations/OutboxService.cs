using System.Text.Json;
using DailyMesh.ServiceTemplate.Api.Shared.Infrastructure.Persistence;
using DailyMesh.ServiceTemplate.Api.Shared.Messaging.Outbox.Interfaces;

namespace DailyMesh.ServiceTemplate.Api.Shared.Messaging.Outbox.Implementations;

public class OutboxService(ApplicationDbContext context) : IOutboxService
{
    public void Add<TMessage>(string topic, string key, TMessage message)
    {
        var outboxMessage = new OutboxMessage
        {
            Topic = topic,
            Key = key,
            Payload = JsonSerializer.Serialize(message)
        };
        
        context.OutboxMessages.Add(outboxMessage);
    }
    
    
}