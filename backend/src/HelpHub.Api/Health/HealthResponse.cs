using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace HelpHub.Api.Health;

public static class HealthResponse
{
    // Sends only the statuses. Error details stay in the server log.
    public static Task WriteAsync(HttpContext context, HealthReport report)
    {
        return context.Response.WriteAsJsonAsync(new
        {
            status = report.Status.ToString(),
            checks = new
            {
                // If this code runs, the API itself is working.
                api = nameof(HealthStatus.Healthy),
                database = report.Entries[DatabaseHealthCheck.Name].Status.ToString(),
            },
        });
    }
}
