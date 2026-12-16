namespace DailyMesh.ServiceTemplate.Api.Shared.Infrastructure.Messaging.Outbox;

public class OutboxOptions
{
    public const string SectionName = "Outbox";

    public bool Enabled { get; set; } = true;
    
    public int BatchSize { get; set; } = 50;
    
    public int PollingInterval { get; set; } = 5;
}