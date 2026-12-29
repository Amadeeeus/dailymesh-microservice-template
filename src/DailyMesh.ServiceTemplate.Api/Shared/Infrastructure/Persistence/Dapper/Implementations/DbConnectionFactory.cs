using System.Data.Common;
using DailyMesh.ServiceTemplate.Api.Shared.Infrastructure.Persistence.Dapper.Interfaces;
using Npgsql;

namespace DailyMesh.ServiceTemplate.Api.Shared.Infrastructure.Persistence.Dapper.Implementations;

public class DbConnectionFactory(NpgsqlDataSource dataSource) : IDbConnectionFactory
{
    public async ValueTask<DbConnection> OpenConnectionAsync(CancellationToken cancellationToken = default)
    {
        return await dataSource.OpenConnectionAsync(cancellationToken);
    }
}