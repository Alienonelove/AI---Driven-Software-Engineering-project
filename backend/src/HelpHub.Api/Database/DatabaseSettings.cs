using Npgsql;

namespace HelpHub.Api.Database;

public static class DatabaseSettings
{
    public static string BuildConnectionString(IConfiguration configuration)
    {
        return new NpgsqlConnectionStringBuilder
        {
            Host = "127.0.0.1",
            Port = int.Parse(Required("POSTGRES_PORT")),
            Database = Required("POSTGRES_DB"),
            Username = Required("POSTGRES_USER"),
            Password = Required("POSTGRES_PASSWORD"),
        }.ConnectionString;

        string Required(string name)
        {
            var value = configuration[name];
            return string.IsNullOrWhiteSpace(value)
                ? throw new InvalidOperationException($"{name} is not set. Copy .env.example to .env and fill it in.")
                : value;
        }
    }
}
