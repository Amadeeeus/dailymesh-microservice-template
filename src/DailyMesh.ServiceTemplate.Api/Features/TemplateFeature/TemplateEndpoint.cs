using FastEndpoints;

namespace DailyMesh.ServiceTemplate.Api.Features.TemplateFeature;

/// <summary>
/// Описание происходящего в эндпоинте
/// </summary>
public class TemplateEndpoint : Endpoint<TemplateRequest, TemplateResponse>
{
    public override void Configure()
    {
        AllowAnonymous();
        Roles("Administrators");
        Permissions("products.create");
        Post("/api/template");
        
        Summary(s =>
        {
            s.Summary = "Creates a new template";
            s.Description = "Creates a new template";
            s.Responses[200] = "200 OK";
            s.Responses[400] = "Bad Request";
            s.Responses[201] = "201 Created";
            s.Responses[500] = "Internal Server Error";
        });
    }

    /// <summary>
    /// Описывает то что происходит в методе
    /// </summary>
    /// <param name="req"></param>
    /// <param name="ct"></param>
    /// <returns></returns>
    public override async Task HandleAsync(TemplateRequest req, CancellationToken ct)
    {
        await Send.OkAsync(ct);
    }
}