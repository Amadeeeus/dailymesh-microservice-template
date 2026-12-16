namespace DailyMesh.ServiceTemplate.Api.Shared.Messaging.Outbox.Interfaces;

public interface IOutboxService
{
    void Add<TMessage>(string topic, string key, TMessage message);
}