namespace MedInfoSystem.Infrastructure.PostgreSql;

public sealed class DatabaseOptions
{
    public string ConnectionString { get; set; } = string.Empty;

    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(ConnectionString))
        {
            throw new InvalidOperationException("PostgreSQL connection string is not configured.");
        }
    }
}
