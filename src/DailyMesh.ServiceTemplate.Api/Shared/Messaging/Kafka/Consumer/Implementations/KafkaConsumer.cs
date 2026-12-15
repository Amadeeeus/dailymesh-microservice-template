using System.Text.Json;
using Confluent.Kafka;
using global::Polly;
using global::Polly.Retry;
using DailyMesh.ServiceTemplate.Api.Configuration.Options;
using DailyMesh.ServiceTemplate.Api.Shared.Messaging.Kafka.Consumer.Interfaces;
using DailyMesh.ServiceTemplate.Api.Shared.Messaging.Kafka.Producer.Interfaces;
using Microsoft.Extensions.Options;

namespace DailyMesh.ServiceTemplate.Api.Shared.Messaging.Kafka.Consumer.Implementations;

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
            var pipeline = new Polly.ResiliencePipelineBuilder().Build();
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

    private async Task ProcessMessageAsync(ConsumeResult<string, string> result, ResiliencePipeline pipeline,  CancellationToken stoppingToken)
    {
        var message = JsonSerializer.Deserialize<TMessage>(result.Message.Value);

        if (message is null)
        {
            throw new JsonException("Deserialized null message");
        }

        var context = new KafkaMessageContext(result.Topic, result.Message.Key, result.Partition.Value,
            result.Offset.Value);
        
        await pipeline.ExecuteAsync(async stoppingToken =>
        {
            await using var scope = factory.CreateAsyncScope();
            
            var handler = scope.ServiceProvider.GetRequiredService<THandler>();
            
            await handler.HandleAsync(message, context, stoppingToken);
            
        },  stoppingToken);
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
}