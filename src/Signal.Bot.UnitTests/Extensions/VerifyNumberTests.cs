using System.Net;
using NSubstitute;
using Signal.Bot.UnitTests.Utils;

namespace Signal.Bot.UnitTests.Extensions;

public class VerifyNumberTests : BotTestBase
{
    [Fact(Timeout = 5000)]
    public async Task VerifyNumberAsync_ValidToken_PostsToVerifyRoute()
    {
        const string token = "verification-token";
        SetupResponse(HttpStatusCode.Created);

        await _client.VerifyNumberAsync(token, cancellationToken: TestContext.Current.CancellationToken);

        await _httpClientMock.Received(1).SendAsync(
            Arg.Is<HttpRequestMessage>(req =>
                req.Method == HttpMethod.Post
                && req.RequestUri!.ToString() == "v1/register/+1234567890/verify/verification-token"),
            Arg.Any<CancellationToken>());
    }

    [Fact(Timeout = 5000)]
    public async Task VerifyNumberAsync_WithPin_CallsHttpClient()
    {
        const string token = "verification-token";
        const string pin = "123456";
        SetupResponse();

        await _client.VerifyNumberAsync(token, pin, cancellationToken: TestContext.Current.CancellationToken);

        await _httpClientMock.Received(1).SendAsync(Arg.Any<HttpRequestMessage>(), Arg.Any<CancellationToken>());
    }
}
