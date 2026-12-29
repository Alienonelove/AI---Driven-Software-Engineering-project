using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using Testcontainers.PostgreSql;

namespace HelpHub.Api.Tests;

public class HealthyDatabaseTests : IAsyncLifetime
{
    private const string HealthyBody =
        """{"status":"Healthy","checks":{"api":"Healthy","database":"Healthy"}}""";

    private readonly string _password = Guid.NewGuid().ToString();
    private readonly PostgreSqlContainer _database;

    public HealthyDatabaseTests()
    {
        // Keep this version the same as in compose.yaml.
        _database = new PostgreSqlBuilder("postgres:18.7")
            .WithDatabase(ApiFactory.Database)
            .WithUsername(ApiFactory.User)
            .WithPassword(_password)
            .Build();
    }

    public Task InitializeAsync() => _database.StartAsync();

    public Task DisposeAsync() => _database.DisposeAsync().AsTask();

    [Fact]
    public async Task Health_returns_200_when_the_database_works()
    {
        await using var api = CreateApi();

        var response = await api.CreateClient().GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(HealthyBody, await response.Content.ReadAsStringAsync());
    }

    [Theory]
    [InlineData(false)] // hangs while connecting
    [InlineData(true)] // hangs on a connection that is already open
    public async Task Health_answers_in_time_and_recovers_when_the_database_hangs(bool alreadyConnected)
    {
        await using var api = CreateApi();
        var client = api.CreateClient();
        if (alreadyConnected)
        {
            await client.GetAsync("/health");
        }

        await _database.PauseAsync();
        var timer = Stopwatch.StartNew();
        var whilePaused = await client.GetAsync("/health");
        timer.Stop();
        await _database.UnpauseAsync();
        var afterwards = await client.GetAsync("/health");

        Assert.Equal(HttpStatusCode.ServiceUnavailable, whilePaused.StatusCode);
        Assert.True(timer.Elapsed < TimeSpan.FromSeconds(5), $"Took {timer.Elapsed}");
        Assert.Equal(HttpStatusCode.OK, afterwards.StatusCode);
    }

    private ApiFactory CreateApi() => new(_database.GetMappedPublicPort(5432), _password);
}

public class UnreachableDatabaseTests
{
    private const string UnhealthyBody =
        """{"status":"Unhealthy","checks":{"api":"Healthy","database":"Unhealthy"}}""";

    private const string Password = "password-that-must-not-leak";

    [Fact]
    public async Task Health_returns_503_when_the_database_is_unreachable()
    {
        await using var api = new ApiFactory(GetUnusedPort(), Password);

        var response = await api.CreateClient().GetAsync("/health");

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        Assert.Equal(UnhealthyBody, await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Health_503_body_has_no_error_details()
    {
        var port = GetUnusedPort();
        await using var api = new ApiFactory(port, Password);

        var response = await api.CreateClient().GetAsync("/health");
        var body = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        Assert.DoesNotContain("exception", body, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("127.0.0.1", body);
        Assert.DoesNotContain(port.ToString(), body);
        Assert.DoesNotContain(ApiFactory.User, body);
        Assert.DoesNotContain(Password, body);
    }

    private static int GetUnusedPort()
    {
        using var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        return ((IPEndPoint)listener.LocalEndpoint).Port;
    }
}
