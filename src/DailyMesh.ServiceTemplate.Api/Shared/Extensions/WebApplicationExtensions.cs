using DailyMesh.ServiceTemplate.Api.Shared.Infrastructure.Healthchecks;
using FastEndpoints;
using FastEndpoints.Swagger;
using Serilog;

namespace DailyMesh.ServiceTemplate.Api.Shared.Extensions;

public static class WebApplicationExtensions
{
    public static WebApplication ConfigureApplication(this WebApplication app)
    {
        app.UseSerilogRequestLogging();
        
        app.UseExceptionHandler();
        
        app.MapApplicationHealthChecks();
        
        app.UseAuthentication();
        
        app.UseAuthorization();
        
        app.UseFastEndpoints(options =>
        {
            options.Errors.UseProblemDetails();
        });
        
        if (app.Environment.IsDevelopment())
        {
            app.UseSwaggerGen();
        }
        return app;
    }
}