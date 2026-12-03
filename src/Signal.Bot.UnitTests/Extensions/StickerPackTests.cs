using NSubstitute;
using Signal.Bot.UnitTests.Utils;

namespace Signal.Bot.UnitTests.Extensions;

public class StickerPackTests : BotTestBase
{
    [Fact(Timeout = 5000)]
    public async Task GetStickerPacksAsync_CallsHttpClient()
    {
        SetupJsonResponse("[]");

        _ = await _client.GetStickerPacksAsync(cancellationToken: TestContext.Current.CancellationToken);

        await _httpClientMock.Received(1).SendAsync(Arg.Any<HttpRequestMessage>(), Arg.Any<CancellationToken>());
    }

    [Fact(Timeout = 5000)]
    public async Task AddStickerPackAsync_CallsHttpClient()
    {
        SetupResponse();

        await _client.AddStickerPackAsync("pack-id", "pack-key", cancellationToken: TestContext.Current.CancellationToken);

        await _httpClientMock.Received(1).SendAsync(Arg.Any<HttpRequestMessage>(), Arg.Any<CancellationToken>());
    }
}

