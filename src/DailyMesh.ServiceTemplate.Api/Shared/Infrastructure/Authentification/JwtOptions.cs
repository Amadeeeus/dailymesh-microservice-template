namespace DailyMesh.ServiceTemplate.Api.Shared.Infrastructure.Authentification;

public class JwtOptions
{
    public const string DefaultScheme = "Jwt";
    
    public string Authority { get; set; } = string.Empty;
    
    public string Audience { get; set; } = string.Empty;
    
    public bool RequireHttpsMetadata { get; set; } = true;

    public int ClockSkewSeconds { get; set; } = 30;
}