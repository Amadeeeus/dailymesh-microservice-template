namespace DailyMesh.ServiceTemplate.Api.Shared.Infrastructure.Observability;

public class TelemetryOptions
{
    public const string SectionName = "Telemetry";
    
    public bool Enabled { get; set; } =  true;

    public string ServiceName { get; set; } = string.Empty;
   
    public string ServiceVersion { get; set; } = "0.0.1";
    
    public string Endpoint { get; set; } = string.Empty;
    
    public double SamplingRatio { get; set; } = 1.0;
}