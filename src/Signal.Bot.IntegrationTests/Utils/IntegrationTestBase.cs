using WireMock.Server;

namespace Signal.Bot.IntegrationTests.Utils;

public abstract class IntegrationTestBase : IAsyncDisposable
{
    protected readonly WireMockServer _mockServer;
    protected readonly SignalBotClient _client;
    protected const string BotNumber = "+491701234567";
    protected const string RecipientNumber = "+491709876543";

    protected IntegrationTestBase()
    {
        _mockServer = WireMockServer.Start();
        _client = new SignalBotClient(x => x.WithBaseUrl(_mockServer.Url!).WithNumber(BotNumber));
    }

    /// <summary>
    /// WireMock.Net decodes a literal '+' in the request path to a space before matching, so a mock for a path
    /// that contains the bot number has to be registered with the decoded form.
    /// </summary>
    protected static string MockPath(string path) => path.Replace('+', ' ');

    public virtual ValueTask DisposeAsync()
    {
        _mockServer.Stop();
        _mockServer.Dispose();
        return ValueTask.CompletedTask;
    }
}
