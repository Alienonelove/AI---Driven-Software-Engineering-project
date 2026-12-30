using Microsoft.Extensions.Diagnostics.HealthChecks;
using Npgsql;

namespace HelpHub.Api.Health;

public class DatabaseHealthCheck(NpgsqlDataSource dataSource) : IHealthCheck
{
    public const string Name = "database";

    // If the query fails, ASP.NET Core logs the error and reports Unhealthy.
    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        // Npgsql can take over 30 seconds to cancel a query when the database hangs.
        // WaitAsync stops waiting as soon as the health check times out.
        await RunQueryAsync().WaitAsync(cancellationToken);
        return HealthCheckResult.Healthy();
    }

    private async Task RunQueryAsync()
    {
        await using var command = dataSource.CreateCommand("SELECT 1");
        command.CommandTimeout = 3;
        await command.ExecuteScalarAsync();
    }
}
