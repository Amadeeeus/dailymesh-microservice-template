using System.Text.Json;
using DailyMesh.ServiceTemplate.Api.Shared.Infrastructure.Messaging.Outbox.Interfaces;
using DailyMesh.ServiceTemplate.Api.Shared.Infrastructure.Persistence;
using DailyMesh.ServiceTemplate.Api.Shared.Infrastructure.Persistence.EntityFrameworkCore;

namespace DailyMesh.ServiceTemplate.Api.Shared.Infrastructure.Messaging.Outbox.Implementations;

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