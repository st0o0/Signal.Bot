using NSubstitute;
using Signal.Bot.UnitTests.Utils;

namespace Signal.Bot.UnitTests.Extensions;

public class ReceiptTests : BotTestBase
{
    [Fact(Timeout = 5000)]
    public async Task SendReceiptAsync_CallsHttpClient()
    {
        SetupResponse();

        await _client.SendReceiptAsync("+100", new DateTime(2025, 1, 15, 10, 30, 0, DateTimeKind.Utc), cancellationToken: TestContext.Current.CancellationToken);

        await _httpClientMock.Received(1).SendAsync(Arg.Any<HttpRequestMessage>(), Arg.Any<CancellationToken>());
    }
}

