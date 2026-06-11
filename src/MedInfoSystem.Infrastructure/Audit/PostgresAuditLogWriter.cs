using System.Text.Json;
using MedInfoSystem.Core.Audit;
using MedInfoSystem.Infrastructure.PostgreSql;

namespace MedInfoSystem.Infrastructure.Audit;

public sealed class PostgresAuditLogWriter
{
    private readonly IPostgresConnectionFactory _connectionFactory;

    public PostgresAuditLogWriter(IPostgresConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task AppendAsync(
        AuditEntry entry,
        CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = """
            insert into mis.audit_logs (
                occurred_at,
                user_id,
                action,
                entity_table,
                entity_id,
                result,
                new_values,
                ip_address,
                correlation_id
            )
            values (
                @occurred_at,
                @user_id,
                @action,
                @entity_table,
                @entity_id,
                @result,
                cast(@new_values as jsonb),
                cast(@ip_address as inet),
                @correlation_id
            )
            """;
        command.Parameters.AddWithValue("occurred_at", entry.OccurredAt.UtcDateTime);
        command.Parameters.AddWithValue("user_id", (object?)entry.ActorUserId ?? DBNull.Value);
        command.Parameters.AddWithValue("action", entry.Action.ToString());
        command.Parameters.AddWithValue("entity_table", entry.ObjectType.ToString());
        command.Parameters.AddWithValue("entity_id", (object?)entry.ObjectId ?? DBNull.Value);
        command.Parameters.AddWithValue("result", ToDbResult(entry.Result));
        command.Parameters.AddWithValue("new_values", JsonSerializer.Serialize(new
        {
            entry.Details,
            entry.Workstation
        }));
        command.Parameters.AddWithValue("ip_address", (object?)entry.ClientAddress ?? DBNull.Value);
        command.Parameters.AddWithValue("correlation_id", DBNull.Value);

        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    private static string ToDbResult(AuditResult result)
    {
        return result switch
        {
            AuditResult.AccessDenied => "denied",
            AuditResult.Failure => "failure",
            _ => "success"
        };
    }
}
