namespace MedInfoSystem.Infrastructure.PostgreSql;

public sealed class DatabaseHealthCheck
{
    private readonly IPostgresConnectionFactory _connectionFactory;

    public DatabaseHealthCheck(IPostgresConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<bool> CanConnectAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = "select 1";
        var result = await command.ExecuteScalarAsync(cancellationToken);
        return result is int value && value == 1;
    }
}
