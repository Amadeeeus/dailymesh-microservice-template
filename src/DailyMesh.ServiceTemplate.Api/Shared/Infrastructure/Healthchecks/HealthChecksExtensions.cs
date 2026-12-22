// #if(useKafka)
using Confluent.Kafka;
// #endif
// #if(useRedis)
using DailyMesh.ServiceTemplate.Api.Shared.Infrastructure.Cashing;
// #endif
// #if(useKafka)
using DailyMesh.ServiceTemplate.Api.Shared.Infrastructure.Messaging.Kafka;
// #endif
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Npgsql;

namespace DailyMesh.ServiceTemplate.Api.Shared.Infrastructure.Healthchecks;

public static class HealthChecksExtensions
{
    public static IServiceCollection AddHealthChecks(this IServiceCollection services, IConfiguration configuration)
    {
        var healthCheckBuilder = services.AddHealthChecks()
            .AddNpgSql(sp => sp.GetRequiredService<NpgsqlDataSource>(),
                name: "postgresql-database",
                failureStatus: HealthStatus.Unhealthy,
                tags: ["ready"],
                timeout: TimeSpan.FromSeconds(5)
            );
            // #if(useRedis)
            var redisOptions = configuration
                                   .GetRequiredSection(RedisOptions.SectionName)
                                   .Get<RedisOptions>() ??
                               throw new InvalidOperationException("Redis configuration is missing");

            healthCheckBuilder.AddRedis(
                redisOptions.ConnectionString,
                name: "redis",
                failureStatus: HealthStatus.Unhealthy,
                tags: ["ready"],
                timeout: TimeSpan.FromSeconds(5)
            );
            // #endif
            
            // #if(useKafka)
            var kafkaOptions = configuration
                                   .GetRequiredSection(KafkaOptions.SectionName)
                                   .Get<KafkaOptions>() ?? 
                               throw new InvalidOperationException("Kafka configuration is missing");
            
            healthCheckBuilder.AddKafka(
                new ProducerConfig
                {
                    BootstrapServers = kafkaOptions.BootstrapServers,
                    MessageTimeoutMs = 3000,
                },
                name: "kafka",
                failureStatus: HealthStatus.Unhealthy,
                tags: ["ready"],
                timeout: TimeSpan.FromSeconds(5)
            );
        // #endif
        
        return services;
    }

    public static WebApplication MapApplicationHealthChecks(this WebApplication app)
    {
        app.MapHealthChecks("/health/live", new HealthCheckOptions
        {
            Predicate = _ => false
        })
            .AllowAnonymous();

        app.MapHealthChecks("/health/ready", new HealthCheckOptions
        {
            Predicate = check => true
        })
            .AllowAnonymous();
        
        return app;
    }
}