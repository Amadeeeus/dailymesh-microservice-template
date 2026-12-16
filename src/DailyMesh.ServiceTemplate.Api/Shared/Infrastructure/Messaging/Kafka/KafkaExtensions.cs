using Confluent.Kafka;
using DailyMesh.ServiceTemplate.Api.Configuration.Options;
using DailyMesh.ServiceTemplate.Api.Shared.Infrastructure.Messaging.Kafka.Consumer;
using DailyMesh.ServiceTemplate.Api.Shared.Infrastructure.Messaging.Kafka.Consumer.Implementations;
using DailyMesh.ServiceTemplate.Api.Shared.Infrastructure.Messaging.Kafka.Consumer.Interfaces;
using DailyMesh.ServiceTemplate.Api.Shared.Infrastructure.Messaging.Kafka.Producer.Implementations;
using DailyMesh.ServiceTemplate.Api.Shared.Infrastructure.Messaging.Kafka.Producer.Interfaces;
using Microsoft.Extensions.Options;

namespace DailyMesh.ServiceTemplate.Api.Shared.Infrastructure.Messaging.Kafka;

public static class KafkaExtensions
{
   public static IServiceCollection AddKafkaMessaging(this IServiceCollection services, IConfiguration configuration)
   {
      services
         .AddOptions<KafkaOptions>()
         .Bind(configuration.GetSection(KafkaOptions.SectionName))
         .Validate(options => 
            !string.IsNullOrWhiteSpace(options.BootstrapServers),
            "Kafka BootstrapServers is required.");

      services.AddSingleton<IProducer<string, string>>(provider =>
      {
         var options = provider
            .GetRequiredService<IOptions<KafkaOptions>>()
            .Value;

         var config = new ProducerConfig
         {
            BootstrapServers = options.BootstrapServers,
            ClientId = options.ClientId,
            Acks = Acks.All,
            EnableIdempotence = true,
            MessageTimeoutMs = options.MessageTimeoutMs,
         };
         
         return new ProducerBuilder<string, string>(config)
            .Build();
      });

      services.AddSingleton<IKafkaProducer, KafkaProducer>();
      
      return services;
   }

   public static IServiceCollection AddKafkaConsumer<TMessage, THandler>(this IServiceCollection services,
      IConfiguration configuration, string consumerName) where THandler : class, IKafkaMessageHandler<TMessage>
   {
      var options = configuration
                       .GetSection($"Kafka:Consumers:{consumerName}")
                       .Get<ConsumerOptions>() ??
                    throw new InvalidOperationException($"Kafka consumer '{consumerName}' is not configured");

      if (string.IsNullOrWhiteSpace(options.Topic) ||
          string.IsNullOrWhiteSpace(options.GroupId) ||
          string.IsNullOrWhiteSpace(options.DeadLetterTopic) ||
          options.Topic == options.DeadLetterTopic ||
          options.MaxRetryAttempts < 0 ||
          options.RetryDelayMs <= 0 ||
          options.MaxPollIntervalMs <= 0)
      {
         throw new InvalidOperationException(
            $"Kafka consumer '{consumerName}' " +
            "has invalid configuration.");
      }

      services.AddScoped<THandler>();

      services.AddSingleton<IHostedService>(provider =>
         ActivatorUtilities.CreateInstance<KafkaConsumer<TMessage, THandler>>(provider, options));
      
      return services;
   }
}