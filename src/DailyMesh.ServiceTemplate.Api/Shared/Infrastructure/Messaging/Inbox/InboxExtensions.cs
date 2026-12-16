using DailyMesh.ServiceTemplate.Api.Shared.Infrastructure.Messaging.Inbox.Implementations;
using DailyMesh.ServiceTemplate.Api.Shared.Infrastructure.Messaging.Inbox.Interfaces;

namespace DailyMesh.ServiceTemplate.Api.Shared.Infrastructure.Messaging.Inbox;

public static class InboxExtensions
{
    public static IServiceCollection AddInboxServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IInboxService, InboxService>();
        
        return services;
    }
}