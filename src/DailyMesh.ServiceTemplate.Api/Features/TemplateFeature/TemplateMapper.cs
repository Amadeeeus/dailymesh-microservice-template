using AutoMapper;

namespace DailyMesh.ServiceTemplate.Api.Features.TemplateFeature;

public class TemplateMapper : Profile
{
    public TemplateMapper()
    {
        CreateMap<TemplateRequest, TemplateResponse>();
    }
}