using NSubstitute;
using Signal.Bot.UnitTests.Utils;

namespace Signal.Bot.UnitTests.Extensions;

public class AccountTests : BotTestBase
{
    [Fact(Timeout = 5000)]
    public async Task UpdateAccountSettingsAsync_DefaultSettings_CallsHttpClient()
    {
        SetupResponse();

        await _client.UpdateAccountSettingsAsync(cancellationToken: TestContext.Current.CancellationToken);

        await _httpClientMock.Received(1).SendAsync(Arg.Any<HttpRequestMessage>(), Arg.Any<CancellationToken>());
    }

    [Fact(Timeout = 5000)]
    public async Task UpdateAccountSettingsAsync_DiscoverableFalse_CallsHttpClient()
    {
        SetupResponse();

        await _client.UpdateAccountSettingsAsync(discoverableByNumber: false,
            cancellationToken: TestContext.Current.CancellationToken);

        await _httpClientMock.Received(1).SendAsync(Arg.Any<HttpRequestMessage>(), Arg.Any<CancellationToken>());
    }

    [Fact(Timeout = 5000)]
    public async Task GetAccountsAsync_CallsHttpClient()
    {
        SetupJsonResponse("[]");

        _ = await _client.GetAccountsAsync(cancellationToken: TestContext.Current.CancellationToken);

        await _httpClientMock.Received(1).SendAsync(Arg.Any<HttpRequestMessage>(), Arg.Any<CancellationToken>());
    }

    [Fact(Timeout = 5000)]
    public async Task RateLimitChallengeAsync_CallsHttpClient()
    {
        SetupResponse();

        await _client.RateLimitChallengeAsync("challenge", "captcha", cancellationToken: TestContext.Current.CancellationToken);

        await _httpClientMock.Received(1).SendAsync(Arg.Any<HttpRequestMessage>(), Arg.Any<CancellationToken>());
    }
}
