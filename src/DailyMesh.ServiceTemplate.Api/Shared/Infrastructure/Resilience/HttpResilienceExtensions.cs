using Microsoft.Extensions.Http.Resilience;
using Polly;

namespace DailyMesh.ServiceTemplate.Api.Shared.Infrastructure.Resilience;

public static class HttpResilienceExtensions
{
    public static IServiceCollection AddApplicationHttpResilience(this IServiceCollection services, IConfiguration configuration)
    {
        var section = configuration.GetRequiredSection(HttpResilienceOptions.SectionName);
        
        var resilenceOptions = section
            .Get<HttpResilienceOptions>() ?? 
                               throw new InvalidOperationException("HTTP resilience configuration is missing");

        services
            .AddOptions<HttpResilienceOptions>()
            .Bind(section)
            .Validate(x => x.AttemptTimeoutSeconds >= 0)
            .Validate(x => x.BreakDurationSeconds >= 0)
            .Validate(x => x.FailureRatio is >= 0 and <= 1)
            .Validate(x => x.MaxRetryAttempts >= 0)
            .Validate(x => x.MinimumThroughput >= 0)
            .Validate(x => x.RetryDelayMilliseconds >= 0)
            .Validate(x => x.SamplingDurationSeconds >= 0)
            .Validate(x => x.TotalTimeoutSeconds >= 0)
            .ValidateOnStart();

        services.ConfigureHttpClientDefaults(builder =>
        {
            builder.ConfigureHttpClient(client =>
            {
                client.Timeout = Timeout.InfiniteTimeSpan;
            });

            builder.AddStandardResilienceHandler(options =>
            {
                options.Retry.MaxRetryAttempts = resilenceOptions.MaxRetryAttempts;

                options.Retry.Delay =
                    TimeSpan.FromMilliseconds(resilenceOptions.RetryDelayMilliseconds);

                options.Retry.BackoffType = DelayBackoffType.Exponential;

                options.Retry.UseJitter = true;

                options.Retry.DisableForUnsafeHttpMethods();

                options.AttemptTimeout.Timeout =
                    TimeSpan.FromSeconds(resilenceOptions.AttemptTimeoutSeconds);

                options.TotalRequestTimeout.Timeout =
                    TimeSpan.FromSeconds(resilenceOptions.TotalTimeoutSeconds);

                options.CircuitBreaker.FailureRatio = resilenceOptions.FailureRatio;

                options.CircuitBreaker.MinimumThroughput = resilenceOptions.MinimumThroughput;

                options.CircuitBreaker.SamplingDuration =
                    TimeSpan.FromSeconds(resilenceOptions.SamplingDurationSeconds);

                options.CircuitBreaker.BreakDuration =
                    TimeSpan.FromSeconds(resilenceOptions.BreakDurationSeconds);
            });
        });
        
        return services;
    }
}