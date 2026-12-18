namespace DailyMesh.ServiceTemplate.Api.Features.TemplateFeature;

public sealed record TemplateRequest
{
    public string Message {get; init; } = string.Empty;
}