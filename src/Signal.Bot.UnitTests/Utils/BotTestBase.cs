using System.Net;
using NSubstitute;

namespace Signal.Bot.UnitTests.Utils;

public abstract class BotTestBase
{
    protected readonly HttpClient _httpClientMock;
    protected readonly SignalBotClient _client;

    protected BotTestBase()
    {
        _httpClientMock = Substitute.For<HttpClient>();
        _client = SignalBotClientFactory.CreateForUnitTests(_httpClientMock);
    }

    protected void SetupJsonResponse(string json = "{}", HttpStatusCode statusCode = HttpStatusCode.OK)
    {
        _httpClientMock.SendAsync(Arg.Any<HttpRequestMessage>(), Arg.Any<CancellationToken>())
            .Returns(_ => Task.FromResult(new HttpResponseMessage(statusCode)
            {
                Content = new StringContent(json)
            }));
    }

    protected void SetupResponse(HttpStatusCode statusCode = HttpStatusCode.OK)
    {
        _httpClientMock.SendAsync(Arg.Any<HttpRequestMessage>(), Arg.Any<CancellationToken>())
            .Returns(_ => Task.FromResult(new HttpResponseMessage(statusCode)));
    }
}

