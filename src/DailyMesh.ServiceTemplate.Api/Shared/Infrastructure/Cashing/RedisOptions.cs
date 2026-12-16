namespace DailyMesh.ServiceTemplate.Api.Shared.Infrastructure.Cashing;

public class RedisOptions
{
    public const string SectionName = "Redis";
    
    public string ConnectionString { get; set; } = string.Empty;
    
    public string InstanceName { get; set; } = string.Empty;

    public int InspirationSeconds { get; set; } = 300;
    
    public int LocalInspirationSeconds { get; set; } = 60;
}