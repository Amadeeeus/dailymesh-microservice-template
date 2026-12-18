namespace DailyMesh.ServiceTemplate.Api.Shared.Infrastructure.Authentification;

public static class AuthentificationExtensions
{
    public static IServiceCollection AddAuthentificationJwt(this IServiceCollection services, IConfiguration configuration)
    {
        var section = configuration.GetRequiredSection(JwtOptions.DefaultScheme);

        var jwtOptions = section.Get<JwtOptions>() ??
                         throw new InvalidOperationException("Jwt configuration is missing");

        services
            .AddOptions<JwtOptions>()
            .Bind(section)
            .Validate(x => !string.IsNullOrWhiteSpace(x.Authority))
            .Validate(x => !string.IsNullOrWhiteSpace(x.Audience))
            .Validate(x=>x.ClockSkewSeconds > 0)
            .ValidateOnStart();

        services.AddAuthentication();
        services.AddAuthorization();
        
        return services;
    }
}