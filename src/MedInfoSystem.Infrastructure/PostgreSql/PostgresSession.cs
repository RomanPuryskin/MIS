using MedInfoSystem.Core.Common;
using Npgsql;

namespace MedInfoSystem.Infrastructure.PostgreSql;

internal static class PostgresSession
{
    public static async Task SetAuditContextAsync(
        NpgsqlConnection connection,
        NpgsqlTransaction transaction,
        OperationContext context,
        CancellationToken cancellationToken)
    {
        await using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = "select set_config('app.user_id', @actor_user_id, true)";
        command.Parameters.AddWithValue("actor_user_id", context.ActorUserId.ToString());
        await command.ExecuteNonQueryAsync(cancellationToken);
    }
}
