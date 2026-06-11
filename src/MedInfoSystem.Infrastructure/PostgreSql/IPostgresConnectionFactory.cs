using Npgsql;

namespace MedInfoSystem.Infrastructure.PostgreSql;

public interface IPostgresConnectionFactory
{
    Task<NpgsqlConnection> OpenConnectionAsync(CancellationToken cancellationToken = default);
}
