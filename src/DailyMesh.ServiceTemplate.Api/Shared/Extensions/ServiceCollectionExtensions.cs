using DailyMesh.ServiceTemplate.Api.Shared.Exceptions;
using DailyMesh.ServiceTemplate.Api.Shared.Infrastructure.Persistence;
using DailyMesh.ServiceTemplate.Api.Shared.Messaging.Outbox;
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
        services.AddOutbox(configuration);
        services.AddExceptionHandler<GlobalExceptionHandler>();
        services.AddProblemDetails();
        
        return services;
    }
}