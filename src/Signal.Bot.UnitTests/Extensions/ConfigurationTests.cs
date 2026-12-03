using NSubstitute;
using Signal.Bot.UnitTests.Utils;

namespace Signal.Bot.UnitTests.Extensions;

public class ConfigurationTests : BotTestBase
{
    [Fact(Timeout = 5000)]
    public async Task GetConfigurationAsync_CallsHttpClient()
    {
        SetupJsonResponse();

        await _client.GetConfigurationAsync(cancellationToken: TestContext.Current.CancellationToken);

        await _httpClientMock.Received(1).SendAsync(Arg.Any<HttpRequestMessage>(), Arg.Any<CancellationToken>());
    }

    [Fact(Timeout = 5000)]
    public async Task SetConfigurationAsync_CallsHttpClient()
    {
        SetupResponse();

        await _client.SetConfigurationAsync("info", cancellationToken: TestContext.Current.CancellationToken);

        await _httpClientMock.Received(1).SendAsync(Arg.Any<HttpRequestMessage>(), Arg.Any<CancellationToken>());
    }
}

