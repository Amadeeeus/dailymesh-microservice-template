namespace DailyMesh.ServiceTemplate.Api.Shared.Messaging.Inbox.Interfaces;

public interface IInboxService
{
    Task<bool> TryRegisterAsync(Guid messageId, string consumerGroup, CancellationToken cancellationToken = default);
}