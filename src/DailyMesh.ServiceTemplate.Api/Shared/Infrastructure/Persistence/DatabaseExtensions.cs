using DailyMesh.ServiceTemplate.Api.Shared.Infrastructure.Persistence.Dapper.Implementations;
using DailyMesh.ServiceTemplate.Api.Shared.Infrastructure.Persistence.Dapper.Interfaces;
using DailyMesh.ServiceTemplate.Api.Shared.Infrastructure.Persistence.EntityFrameworkCore;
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
        
        // #if(useDapper || useEfCore)
        
        services.AddSingleton<NpgsqlDataSource>(_ => 
            NpgsqlDataSource.Create(connectionString));

        //#endif
        
        // #if(useEfCore)
        services.AddDbContext<ApplicationDbContext>((provider, options) =>
        {
            options.UseNpgsql(provider.GetRequiredService<NpgsqlDataSource>());
        }); 
        // #endif
        
        // #if(useDapper)
        
        services.AddSingleton<IDbConnectionFactory, DbConnectionFactory>(); 
        
        //#endif
        return services;
    }
}