using Microsoft.Extensions.Caching.Hybrid;

namespace DailyMesh.ServiceTemplate.Api.Shared.Infrastructure.Cashing;

public static class CashingExtensions
{
    public static IServiceCollection AddCashing(this IServiceCollection services, IConfiguration configuration)
    {
        var section = configuration.GetRequiredSection(RedisOptions.SectionName);

        var redisOptions = configuration.Get<RedisOptions>() ??
                           throw new InvalidOperationException("Redis configuration is missing");

        services
            .AddOptions<RedisOptions>()
            .Bind(section)
            .Validate(x =>
                !string.IsNullOrWhiteSpace(x.ConnectionString))
            .Validate(x =>
                !string.IsNullOrWhiteSpace(x.InstanceName))
            .Validate(x => x.InspirationSeconds > 0)
            .Validate(x => x.LocalInspirationSeconds < x.InspirationSeconds)
            .ValidateOnStart();

        services.AddStackExchangeRedisCache(options =>
        {
            options.Configuration = redisOptions.ConnectionString;
            options.InstanceName = redisOptions.InstanceName;
        });

        services.AddHybridCache(options =>
        {
            options.DefaultEntryOptions =
                new HybridCacheEntryOptions
                {
                    Expiration = TimeSpan.FromSeconds(redisOptions.InspirationSeconds),
                    LocalCacheExpiration =  TimeSpan.FromSeconds(redisOptions.LocalInspirationSeconds)
                };
        });
        
        return services;
    }
}