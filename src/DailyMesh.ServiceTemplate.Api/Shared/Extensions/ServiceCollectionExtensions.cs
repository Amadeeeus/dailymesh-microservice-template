using DailyMesh.ServiceTemplate.Api.Shared.Exceptions;
using DailyMesh.ServiceTemplate.Api.Shared.Infrastructure.Authentification;
// #if(useRedis)
using DailyMesh.ServiceTemplate.Api.Shared.Infrastructure.Cashing;
// #endif
using DailyMesh.ServiceTemplate.Api.Shared.Infrastructure.Healthchecks;
//#if (useKafka && useEfCore && useInbox)
using DailyMesh.ServiceTemplate.Api.Shared.Infrastructure.Messaging.Inbox;
// #endif

// #if(useKafka)
using DailyMesh.ServiceTemplate.Api.Shared.Infrastructure.Messaging.Kafka;
// #endif

// #if(useOutbox && useKafka && useEfCore)
using DailyMesh.ServiceTemplate.Api.Shared.Infrastructure.Messaging.Outbox;
// #endif

// #if(useTelemetry)
using DailyMesh.ServiceTemplate.Api.Shared.Infrastructure.Observability;
// #endif
using DailyMesh.ServiceTemplate.Api.Shared.Infrastructure.Persistence;
// #if(useHttpResilience)
using DailyMesh.ServiceTemplate.Api.Shared.Infrastructure.Resilience;
// #endif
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
        // #if(useDapper || useEfCore)
        services.AddDatabase(configuration);
        // #endif
        // #if(useRedis)
        services.AddCashing(configuration);
        // #endif
        // #if(useKafka)
        services.AddKafkaMessaging(configuration);
        // #endif
        //#if (useKafka && useEfCore && useInbox)
        services.AddInboxServices(configuration);
        // #endif
        services.AddAuthentificationJwt(configuration);
        services.AddHealthChecks(configuration);
        // #if(useTelemetry)
        services.AddApplicationTelemetry(configuration);
        // #endif
        // #if (useHttpResilience)
        services.AddApplicationHttpResilience(configuration);
        // #else
        // services.AddHttpClient()
        // #endif
        //#if (useKafka && useEfCore && useOutbox)
        services.AddOutbox(configuration);
        // #endif
        services.AddExceptionHandler<GlobalExceptionHandler>();
        services.AddProblemDetails();
        
        return services;
    }
}