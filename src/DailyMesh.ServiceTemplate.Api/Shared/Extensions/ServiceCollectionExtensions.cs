using DailyMesh.ServiceTemplate.Api.Shared.Exceptions;
using DailyMesh.ServiceTemplate.Api.Shared.Infrastructure.Authentification;
using DailyMesh.ServiceTemplate.Api.Shared.Infrastructure.Cashing;
using DailyMesh.ServiceTemplate.Api.Shared.Infrastructure.Healthchecks;
using DailyMesh.ServiceTemplate.Api.Shared.Infrastructure.Messaging.Inbox;
using DailyMesh.ServiceTemplate.Api.Shared.Infrastructure.Messaging.Kafka;
using DailyMesh.ServiceTemplate.Api.Shared.Infrastructure.Messaging.Outbox;
using DailyMesh.ServiceTemplate.Api.Shared.Infrastructure.Observability;
using DailyMesh.ServiceTemplate.Api.Shared.Infrastructure.Persistence;
using DailyMesh.ServiceTemplate.Api.Shared.Infrastructure.Resilence;
using FastEndpoints;
using FastEndpoints.Swagger;

namespace DailyMesh.ServiceTemplate.Api.Shared.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddFastEndpoints();
        services.SwaggerDocument();
        
        services.AddDatabase(configuration);
        services.AddCashing(configuration);
        services.AddKafkaMessaging(configuration);
        services.AddInboxServices(configuration);
        services.AddAuthentificationJwt(configuration);
        services.AddHealthChecks(configuration);
        services.AddApplicationTelemetry(configuration);
        services.AddApplicationHttpResilence(configuration);
        services.AddOutbox(configuration);
        services.AddInboxServices(configuration);
        services.AddExceptionHandler<GlobalExceptionHandler>();
        services.AddProblemDetails();
        
        return services;
    }
}