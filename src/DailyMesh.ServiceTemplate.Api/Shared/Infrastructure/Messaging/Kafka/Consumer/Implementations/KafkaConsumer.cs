using System.Text.Json;
using Confluent.Kafka;
//#if (useKafka && useEfCore && useInbox)
using DailyMesh.ServiceTemplate.Api.Shared.Infrastructure.Messaging.Inbox.Interfaces;
// #endif
//#if (useKafka)
using DailyMesh.ServiceTemplate.Api.Shared.Infrastructure.Messaging.Kafka.Consumer.Interfaces;
using DailyMesh.ServiceTemplate.Api.Shared.Infrastructure.Messaging.Kafka.Producer.Interfaces;
// #endif
//#if (useEfCore)
using DailyMesh.ServiceTemplate.Api.Shared.Infrastructure.Persistence.EntityFrameworkCore;
// #endif
using Microsoft.Extensions.Options;
using Polly;
using Polly.Retry;

namespace DailyMesh.ServiceTemplate.Api.Shared.Infrastructure.Messaging.Kafka.Consumer.Implementations;

public class KafkaConsumer<TMessage, THandler>(
    IOptions<KafkaOptions> options, 
    ConsumerOptions consumerOptions, 
    IServiceScopeFactory factory, 
    ILogger<KafkaConsumer<TMessage, 
        THandler>> logger, IKafkaProducer producer) : BackgroundService where THandler : class, IKafkaMessageHandler<TMessage>
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var config = new ConsumerConfig
        {
            BootstrapServers = options.Value.BootstrapServers,
            ClientId = options.Value.ClientId,
            GroupId = options.Value.GroupId,
            
            AutoOffsetReset = AutoOffsetReset.Earliest,
            EnableAutoCommit =  false,
            EnableAutoOffsetStore =  false,
            MaxPollIntervalMs = consumerOptions.MaxPollIntervalMs
        };

        using var consumer = new ConsumerBuilder<string, string>(config).Build();
        
        consumer.Subscribe(consumerOptions.Topic);
        
        logger.LogInformation("Kafka consumer starting. Topic: {Topic}, Group: {GroupId}", consumerOptions.Topic, consumerOptions.GroupId);

        var retryPipeline = CreateRetryPipeline();
        
        try
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                var result = consumer.Consume(stoppingToken);

                try
                {
                    await ProcessMessageAsync(
                        result,
                        retryPipeline,
                        stoppingToken);
                }
                catch (Exception exception)
                    when (exception is not OperationCanceledException
                          && !stoppingToken.IsCancellationRequested)
                {
                    await SendToDeadLetterAsync(
                        result,
                        exception,
                        stoppingToken);
                }

                stoppingToken.ThrowIfCancellationRequested();

                consumer.Commit(result);

                logger.LogDebug(
                    "Offset committed. Topic: {Topic}, " +
                    "Partition: {Partition}, Offset: {Offset}",
                    result.Topic,
                    result.Partition.Value,
                    result.Offset.Value);
            }
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            logger.LogInformation("Kafka consumer stopping. Topic: {Topic}", consumerOptions.Topic);
        }

        catch (Exception ex)
        {
            logger.LogError(ex, "Kafka consumer failed. Topic: {Topic}", consumerOptions.Topic);

            throw;
        }
        finally
        {
            consumer.Close();
            var pipeline = new ResiliencePipelineBuilder().Build();
        }
    }
    
    private ResiliencePipeline CreateRetryPipeline()
    {
        var builder = new ResiliencePipelineBuilder();

        if (consumerOptions.MaxRetryAttempts == 0)
        {
            return builder.Build();
        }

        return builder.AddRetry(new RetryStrategyOptions
            {
                MaxRetryAttempts = consumerOptions.MaxRetryAttempts,

                Delay = TimeSpan.FromMilliseconds(
                    consumerOptions.RetryDelayMs),

                BackoffType = DelayBackoffType.Exponential,

                UseJitter = true,

                ShouldHandle = new PredicateBuilder()
                    .Handle<Exception>(exception =>
                        exception is not OperationCanceledException
                        && exception is not JsonException),

                OnRetry = args =>
                {
                    logger.LogWarning(
                        args.Outcome.Exception,
                        "Kafka processing failed. Retry: {Attempt}",
                        args.AttemptNumber + 1);

                    return ValueTask.CompletedTask;
                }
            })
            .Build();
    }

    private async Task ProcessMessageAsync(
        ConsumeResult<string, string> result,
        ResiliencePipeline retryPipeline,
        CancellationToken ct)
    {
        var message = JsonSerializer.Deserialize<TMessage>(
            result.Message.Value);

        if (message is null)
        {
            throw new JsonException(
                "Kafka message deserialization failed.");
        }

        var context = new KafkaMessageContext(
            result.Topic,
            result.Message.Key,
            result.Partition.Value,
            result.Offset.Value,
            GetMessageId(result));

        await retryPipeline.ExecuteAsync(async token =>
        {
            await using var scope =
                factory.CreateAsyncScope();

            var handler = scope.ServiceProvider
                .GetRequiredService<THandler>();

            // #if (useEfCore)
            var dbContext = scope.ServiceProvider
                .GetRequiredService<ApplicationDbContext>();

            await using var transaction =
                await dbContext.Database
                    .BeginTransactionAsync(token);
            // #endif

            // #if (useKafka && useEfCore && useInbox)
            var inboxService = scope.ServiceProvider
                .GetRequiredService<IInboxService>();

            if (context.MessageId is { } messageId)
            {
                var registered =
                    await inboxService.TryRegisterAsync(
                        messageId,
                        consumerOptions.GroupId,
                        token);

                if (!registered)
                {
                    logger.LogDebug(
                        "Message {MessageId} already processed.",
                        messageId);

                    await transaction.CommitAsync(token);

                    return;
                }
            }
            // #endif

            await handler.HandleAsync(
                message,
                context,
                token);

            // #if (useEfCore)
            await dbContext.SaveChangesAsync(token);

            await transaction.CommitAsync(token);
            // #endif

        }, ct);
    }
    
    private async Task SendToDeadLetterAsync(
        ConsumeResult<string, string> result,
        Exception exception,
        CancellationToken ct)
    {
        var message = new DeadLetterMessage(
            result.Topic,
            consumerOptions.GroupId,
            result.Message.Key,
            result.Message.Value,
            result.Partition.Value,
            result.Offset.Value,
            exception.GetType().Name,
            DateTimeOffset.UtcNow);

        await producer.ProduceAsync(
            consumerOptions.DeadLetterTopic,
            $"{result.Topic}:{result.Partition.Value}:{result.Offset.Value}",
            message,
            ct);

        logger.LogError(
            exception,
            "Message moved to Dead Letter Topic {Topic}. " +
            "Original partition: {Partition}, Offset: {Offset}",
            consumerOptions.DeadLetterTopic,
            result.Partition.Value,
            result.Offset.Value);
    }

    private static Guid? GetMessageId(ConsumeResult<string, string> result)
    {
        var header = result.Message.Headers?
            .LastOrDefault(x => x.Key == "message-id");

        var bytes = header?.GetValueBytes();
        
        return bytes is { Length: 16} 
            ? new Guid(bytes) 
            : null;
    }
}