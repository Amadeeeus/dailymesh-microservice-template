using Npgsql;
using OpenTelemetry.Exporter;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

namespace DailyMesh.ServiceTemplate.Api.Shared.Infrastructure.Observability;

public static class TelemetryExtensions
{
    public static IServiceCollection AddApplicationTelemetry(this IServiceCollection services, IConfiguration configuration)
    {
        var section = configuration.GetRequiredSection(TelemetryOptions.SectionName);
        
        var telemetryOptions = configuration
            .Get<TelemetryOptions>() ??
                               throw new InvalidOperationException("Telemetry configuration is missing");

        if (!telemetryOptions.Enabled)
        {
            return services;
        }

        services
            .AddOptions<TelemetryOptions>()
            .Bind(section)
            .Validate(x=>string.IsNullOrWhiteSpace(
                x.ServiceName))
            .Validate(x=>Uri.TryCreate(
                x.Endpoint,
                UriKind.Absolute,
                out _)).Validate(x=>x.SamplingRatio is >= 0 and <= 1)
            .ValidateOnStart();

        services.AddOpenTelemetry().ConfigureResource(resource =>
        {
            resource.AddService(
                serviceName: telemetryOptions.ServiceName,
                serviceVersion: telemetryOptions.ServiceVersion);
        })
            .WithTracing(tracing =>
            {
                tracing.SetSampler(
                    new ParentBasedSampler(
                        new TraceIdRatioBasedSampler(telemetryOptions.SamplingRatio)))
                    .AddAspNetCoreInstrumentation(options =>
                    {
                        options.Filter = context => !context.Request.Path.StartsWithSegments("/health");
                    })
                    .AddHttpClientInstrumentation()
                    .AddNpgsql()
                    .AddSource(telemetryOptions.ServiceName)
                    .AddOtlpExporter(options =>
                    {
                       options.Endpoint = new Uri(telemetryOptions.Endpoint);

                       options.Protocol = OtlpExportProtocol.Grpc;
                    });
            })
            .WithMetrics(metrics =>
            {
                metrics
                    .AddAspNetCoreInstrumentation()
                    .AddHttpClientInstrumentation()
                    .AddRuntimeInstrumentation()
                    .AddMeter("Npgsql")
                    .AddOtlpExporter(options =>
                    {
                        options.Endpoint = new Uri(telemetryOptions.Endpoint);
                        options.Protocol = OtlpExportProtocol.Grpc;
                    });
            });
                
        return services;
    }
}