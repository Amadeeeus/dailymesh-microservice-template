// #if(useDapper)
using DailyMesh.ServiceTemplate.Api.Shared.Infrastructure.Persistence.Dapper.Implementations;
using DailyMesh.ServiceTemplate.Api.Shared.Infrastructure.Persistence.Dapper.Interfaces;
//#endif
// #if(useEfCore)
using DailyMesh.ServiceTemplate.Api.Shared.Infrastructure.Persistence.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
//#endif
using Npgsql;

namespace DailyMesh.ServiceTemplate.Api.Shared.Infrastructure.Persistence;

public static class DatabaseExtensions
{
    public static IServiceCollection AddDatabase(this IServiceCollection services, IConfiguration configuration)
    {
        // #if(useDapper || useEfCore)
        var connectionString = configuration
            .GetConnectionString("DefaultConnection") 
                               ?? throw new InvalidOperationException("Не найдена конфигурация БД");
        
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