using DailyMesh.ServiceTemplate.Api.Shared.Infrastructure.Messaging.Kafka.Producer.Interfaces;
using DailyMesh.ServiceTemplate.Api.Shared.Infrastructure.Persistence;
using DailyMesh.ServiceTemplate.Api.Shared.Infrastructure.Persistence.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace DailyMesh.ServiceTemplate.Api.Shared.Infrastructure.Messaging.Outbox.Implementations;

public class OutboxProcessor(
    IServiceScopeFactory scopeFactory,
    IKafkaProducer producer,
    IOptions<OutboxOptions> options,
    ILogger<OutboxProcessor> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(options.Value.PollingInterval));

        try
        {
            do
            {
                try
                {
                    await ProcessBatchAsync(stoppingToken);
                }
                catch (Exception ex) when (!stoppingToken.IsCancellationRequested)
                {
                    logger.LogError(ex, "Error processing outbox queue");
                }
            } while (await timer.WaitForNextTickAsync(stoppingToken));
        }
        catch (OperationCanceledException) when
            (stoppingToken.IsCancellationRequested)
        {
            logger.LogInformation("Cancellation requested");
        }
    }

    private async Task ProcessBatchAsync(CancellationToken stoppingToken)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var messages = await dbContext.OutboxMessages
            .Where(x => x.ProcessedAt == null)
            .OrderBy(x => x.CreatedAt)
            .ThenBy(x => x.MessageId)
            .Take(options.Value.BatchSize)
            .ToListAsync(stoppingToken);

        foreach (var message in messages)
        {
            await producer.ProduceRawAsync(message.Topic, message.Key, message.Payload, stoppingToken, messageId: message.MessageId);
            
            message.ProcessedAt = DateTime.UtcNow;
            
            await dbContext.SaveChangesAsync(stoppingToken);
        }
        
    }
}