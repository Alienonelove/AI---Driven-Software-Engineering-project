using HelpHub.Api.Database;
using HelpHub.Api.Health;
using Npgsql;

// In development, read the same .env file as Docker Compose.
// NoClobber means real environment variables win over .env.
if (Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Development")
{
    DotNetEnv.Env.NoClobber().TraversePath().Load();
}

var builder = WebApplication.CreateBuilder(args);

var connectionString = DatabaseSettings.BuildConnectionString(builder.Configuration);
builder.Services.AddSingleton(_ => NpgsqlDataSource.Create(connectionString));

// The timeout keeps /health fast even when the database does not answer.
builder.Services.AddHealthChecks()
    .AddCheck<DatabaseHealthCheck>(DatabaseHealthCheck.Name, timeout: TimeSpan.FromSeconds(3));

var app = builder.Build();

// Public: the health page and the deployment check have no login.
app.MapHealthChecks("/health", new() { ResponseWriter = HealthResponse.WriteAsync });

app.Run();
