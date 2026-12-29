using System.Data.Common;

namespace DailyMesh.ServiceTemplate.Api.Shared.Infrastructure.Persistence.Dapper.Interfaces;

public interface IDbConnectionFactory
{
    ValueTask<DbConnection> OpenConnectionAsync(CancellationToken cancellationToken = default);
}