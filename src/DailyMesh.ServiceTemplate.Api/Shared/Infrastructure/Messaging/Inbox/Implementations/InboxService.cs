using DailyMesh.ServiceTemplate.Api.Shared.Infrastructure.Messaging.Inbox.Interfaces;
using DailyMesh.ServiceTemplate.Api.Shared.Infrastructure.Persistence;
using DailyMesh.ServiceTemplate.Api.Shared.Infrastructure.Persistence.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace DailyMesh.ServiceTemplate.Api.Shared.Infrastructure.Messaging.Inbox.Implementations;

public class InboxService(
    ApplicationDbContext dbContext) : IInboxService
{
    public async Task<bool> TryRegisterAsync(
        Guid messageId,
        string consumerGroup,
        CancellationToken ct = default)
    {
        if (dbContext.Database.CurrentTransaction is null)
        {
            throw new InvalidOperationException(
                "Inbox requires an active transaction.");
        }

        var affectedRows = await dbContext.Database
            .ExecuteSqlInterpolatedAsync(
                $"""
                 INSERT INTO inbox_messages
                     (message_id, consumer_group, processed_at)
                 VALUES
                     ({messageId}, {consumerGroup}, {DateTimeOffset.UtcNow})
                 ON CONFLICT (message_id, consumer_group)
                 DO NOTHING
                 """,
                ct);

        return affectedRows > 0;
    }
}