namespace DailyMesh.ServiceTemplate.Api.Shared.Infrastructure.Resilience;

public class HttpResilienceOptions
{
    public const string SectionName = "HttpResilience";
    
    public int MaxRetryAttempts { get; set; } = 3;
    
    public int RetryDelayMilliseconds { get; set; } = 500;
    
    public int AttemptTimeoutSeconds { get; set; } = 5;
    
    public int TotalTimeoutSeconds { get; set; } = 30;
    
    public double FailureRatio  { get; set; } = 0.5;
    
    public int MinimumThroughput { get; set; } = 10;
    
    public int SamplingDurationSeconds { get; set; } = 30;
    
    public int BreakDurationSeconds { get; set; } = 15;
}