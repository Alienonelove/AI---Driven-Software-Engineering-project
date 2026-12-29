using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace HelpHub.Api.Tests;

/// <summary>Runs the API inside a test, connected to the given database.</summary>
public class ApiFactory(int port, string password) : WebApplicationFactory<Program>
{
    public const string Database = "helphub_test";
    public const string User = "helphub_test_user";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.UseSetting("POSTGRES_PORT", port.ToString());
        builder.UseSetting("POSTGRES_DB", Database);
        builder.UseSetting("POSTGRES_USER", User);
        builder.UseSetting("POSTGRES_PASSWORD", password);
    }
}
