namespace DailyMesh.ServiceTemplate.Api.Shared.Infrastructure.Messaging.Outbox.Interfaces;

public interface IOutboxService
{
    void Add<TMessage>(string topic, string key, TMessage message);
}