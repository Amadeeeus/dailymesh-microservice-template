using DailyMesh.ServiceTemplate.Api.Shared.Infrastructure.Persistence.Interfaces;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace DailyMesh.ServiceTemplate.Api.Shared.Infrastructure.Persistence;

public static class DatabaseExtensions
{
    public static IServiceCollection AddDatabase(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration
            .GetConnectionString("DefaultConnection") 
                               ?? throw new InvalidOperationException("Не найдена конфигурация БД");
        
        services.AddSingleton<NpgsqlDataSource>(_ => 
            NpgsqlDataSource.Create(connectionString));

        services.AddDbContext<ApplicationDbContext>((provider, options) =>
        {
            options.UseNpgsql(provider.GetRequiredService<NpgsqlDataSource>());
        });
        
        services.AddSingleton<IDbConnectionFactory, DbConnectionFactory>();
        
        return services;
    }
}