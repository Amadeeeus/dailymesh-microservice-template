using System.Data.Common;
using DailyMesh.ServiceTemplate.Api.Shared.Infrastructure.Persistence.Interfaces;
using Npgsql;

namespace DailyMesh.ServiceTemplate.Api.Shared.Infrastructure.Persistence;

public class DbConnectionFactory(NpgsqlDataSource dataSource) : IDbConnectionFactory
{
    public async ValueTask<DbConnection> OpenConnectionAsync(CancellationToken cancellationToken = default)
    {
        return await dataSource.OpenConnectionAsync(cancellationToken);
    }
}