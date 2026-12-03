using NSubstitute;
using Signal.Bot.UnitTests.Utils;

namespace Signal.Bot.UnitTests.Extensions;

public class IdentityTests : BotTestBase
{
    [Fact(Timeout = 5000)]
    public async Task GetIdentitiesAsync_CallsHttpClient()
    {
        SetupJsonResponse("[]");

        _ = await _client.GetIdentitiesAsync(cancellationToken: TestContext.Current.CancellationToken);

        await _httpClientMock.Received(1).SendAsync(Arg.Any<HttpRequestMessage>(), Arg.Any<CancellationToken>());
    }

    [Fact(Timeout = 5000)]
    public async Task TrustIdentityAsync_CallsHttpClient()
    {
        SetupResponse();

        await _client.TrustIdentityAsync("+1234567890", cancellationToken: TestContext.Current.CancellationToken);

        await _httpClientMock.Received(1).SendAsync(Arg.Any<HttpRequestMessage>(), Arg.Any<CancellationToken>());
    }
}

