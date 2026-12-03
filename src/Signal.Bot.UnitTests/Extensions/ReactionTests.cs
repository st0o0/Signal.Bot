using NSubstitute;
using Signal.Bot.UnitTests.Utils;

namespace Signal.Bot.UnitTests.Extensions;

public class ReactionTests : BotTestBase
{
    [Fact(Timeout = 5000)]
    public async Task AddReactionAsync_CallsHttpClient()
    {
        SetupResponse();

        await _client.AddReactionAsync("👍", "+100", "+100", new DateTime(2025, 1, 15, 10, 30, 0, DateTimeKind.Utc), cancellationToken: TestContext.Current.CancellationToken);

        await _httpClientMock.Received(1).SendAsync(Arg.Any<HttpRequestMessage>(), Arg.Any<CancellationToken>());
    }

    [Fact(Timeout = 5000)]
    public async Task RemoveReactionAsync_CallsHttpClient()
    {
        SetupResponse(System.Net.HttpStatusCode.NoContent);

        await _client.RemoveReactionAsync("👍", "+100", "+100",
            new DateTime(2025, 1, 15, 10, 30, 0, DateTimeKind.Utc), cancellationToken: TestContext.Current.CancellationToken);

        await _httpClientMock.Received(1).SendAsync(Arg.Any<HttpRequestMessage>(), Arg.Any<CancellationToken>());
    }
}

