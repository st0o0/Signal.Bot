using NSubstitute;
using Signal.Bot.UnitTests.Utils;

namespace Signal.Bot.UnitTests.Extensions;

public class ContactTests : BotTestBase
{
    [Fact(Timeout = 5000)]
    public async Task GetContactsAsync_CallsHttpClient()
    {
        SetupJsonResponse("[]");

        _ = await _client.GetContactsAsync(cancellationToken: TestContext.Current.CancellationToken);

        await _httpClientMock.Received(1).SendAsync(Arg.Any<HttpRequestMessage>(), Arg.Any<CancellationToken>());
    }

    [Fact(Timeout = 5000)]
    public async Task UpdateContactAsync_CallsHttpClient()
    {
        SetupResponse();

        await _client.UpdateContactAsync("+199", cancellationToken: TestContext.Current.CancellationToken);

        await _httpClientMock.Received(1).SendAsync(Arg.Any<HttpRequestMessage>(), Arg.Any<CancellationToken>());
    }

    [Fact(Timeout = 5000)]
    public async Task SyncContactsAsync_CallsHttpClient()
    {
        SetupResponse();

        await _client.SyncContactsAsync(cancellationToken: TestContext.Current.CancellationToken);

        await _httpClientMock.Received(1).SendAsync(Arg.Any<HttpRequestMessage>(), Arg.Any<CancellationToken>());
    }

    [Fact(Timeout = 5000)]
    public async Task GetContactAsync_CallsHttpClient()
    {
        SetupJsonResponse();

        _ = await _client.GetContactAsync("contact-id", cancellationToken: TestContext.Current.CancellationToken);

        await _httpClientMock.Received(1).SendAsync(Arg.Any<HttpRequestMessage>(), Arg.Any<CancellationToken>());
    }
}

