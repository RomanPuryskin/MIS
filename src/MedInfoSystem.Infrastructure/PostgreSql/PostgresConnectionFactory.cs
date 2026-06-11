using Npgsql;

namespace MedInfoSystem.Infrastructure.PostgreSql;

public sealed class PostgresConnectionFactory : IPostgresConnectionFactory, IAsyncDisposable
{
    private readonly NpgsqlDataSource _dataSource;

    public PostgresConnectionFactory(DatabaseOptions options)
    {
        options.Validate();
        _dataSource = NpgsqlDataSource.Create(options.ConnectionString);
    }

    public async Task<NpgsqlConnection> OpenConnectionAsync(CancellationToken cancellationToken = default)
    {
        return await _dataSource.OpenConnectionAsync(cancellationToken);
    }

    public async ValueTask DisposeAsync()
    {
        await _dataSource.DisposeAsync();
    }
}
