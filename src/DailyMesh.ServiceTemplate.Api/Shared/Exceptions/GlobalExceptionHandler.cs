using System.Diagnostics;
using Microsoft.AspNetCore.Diagnostics;
using ProblemDetails = Microsoft.AspNetCore.Mvc.ProblemDetails;

namespace DailyMesh.ServiceTemplate.Api.Shared.Exceptions;

public sealed class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger, IWebHostEnvironment environment) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken ct)
    {
        var (statusCode, title) = exception switch
        {
            NotFoundException =>
                (StatusCodes.Status404NotFound, "Not found"),

            ConflictException =>
                (StatusCodes.Status409Conflict, "Conflict"),

            BadRequestException =>
                (StatusCodes.Status400BadRequest, "Bad Request"),

            _ => (StatusCodes.Status500InternalServerError, "Internal Server Error")
        };

        var traceId = Activity.Current?.TraceId.ToString() 
                      ?? context.TraceIdentifier;

        if (statusCode >= 500)
        {
            logger.LogError(exception, "Unhandled exception. TraceId: {TraceId}",  traceId);
        }
        else
        {
            logger.LogWarning("Request failed: {Message}. TraceId: {TraceId}", exception.Message, traceId);
        }

        var problemDetails = new ProblemDetails()
        {
            Status = statusCode,
            Title = title,
            Detail = statusCode < 500 || environment.IsDevelopment()
                ? exception.Message
                : "An unexpected error occurred.",
            Instance = context.Request.Path,
        };

        problemDetails.Extensions["traceId"] = traceId;
        
        context.Response.StatusCode = statusCode;
        
        await context.Response.WriteAsJsonAsync(
            problemDetails, 
            options: null, 
            contentType: "application/problem+json", 
            cancellationToken: ct);
        
        return true;
    }
}