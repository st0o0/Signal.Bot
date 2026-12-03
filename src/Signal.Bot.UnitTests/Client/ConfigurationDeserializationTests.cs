using Signal.Bot.UnitTests.Utils;

namespace Signal.Bot.UnitTests.Client;

public class ConfigurationDeserializationTests
{
    private static SignalBotClient CreateClient(StubHttpMessageHandler handler)
        => SignalBotClientFactory.CreateForUnitTests(
            new HttpClient(handler) { BaseAddress = new Uri("http://localhost:8080") });

    [Fact(Timeout = 5000)]
    public async Task GetConfigurationAsync_ReadsLevelFromTheNameTheServerSends()
    {
        // signal-cli-rest-api declares `Level string `json:"Level"`` (capital L) in api.LoggingConfiguration.
        using var client = CreateClient(StubHttpMessageHandler.Json("""{"logging":{"Level":"info"}}"""));

        var configuration = await client.GetConfigurationAsync(TestContext.Current.CancellationToken);

        Assert.Equal("info", configuration.Logging?.Level);
    }

    [Fact(Timeout = 5000)]
    public async Task GetConfigurationAsync_DoesNotReadLowerCaseLevel()
    {
        using var client = CreateClient(StubHttpMessageHandler.Json("""{"logging":{"level":"info"}}"""));

        var configuration = await client.GetConfigurationAsync(TestContext.Current.CancellationToken);

        Assert.Null(configuration.Logging?.Level);
    }

    [Fact(Timeout = 5000)]
    public async Task SetConfigurationAsync_SendsLevelWithTheNameTheServerExpects()
    {
        var handler = StubHttpMessageHandler.Status(System.Net.HttpStatusCode.NoContent);
        using var client = CreateClient(handler);

        await client.SetConfigurationAsync("debug", TestContext.Current.CancellationToken);

        var request = Assert.Single(handler.Requests);
        Assert.Equal("""{"logging":{"Level":"debug"}}""", request.Body);
    }
}
