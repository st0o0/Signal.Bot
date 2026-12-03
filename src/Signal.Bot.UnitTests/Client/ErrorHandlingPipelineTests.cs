using System.Net;
using System.Text.Json;
using R3;
using Signal.Bot.Exceptions;
using Signal.Bot.UnitTests.Utils;

namespace Signal.Bot.UnitTests.Client;

public class ErrorHandlingPipelineTests
{
    private const string BaseUrl = "http://localhost:8080";

    private static SignalBotClient CreateClient(StubHttpMessageHandler handler)
        => SignalBotClientFactory.CreateForUnitTests(
            new HttpClient(handler) { BaseAddress = new Uri(BaseUrl) });

    [Fact(Timeout = 5000)]
    public async Task SendMessageAsync_On400_ThrowsRequestExceptionWithStatusCodeAndServerMessage()
    {
        var handler = StubHttpMessageHandler.Json("""{"error":"boom from server"}""", HttpStatusCode.BadRequest);
        using var client = CreateClient(handler);
        var published = new List<Exception>();
        using var subscription = client.OnException.Subscribe(published.Add);

        var exception = await Assert.ThrowsAsync<RequestException>(() =>
            client.SendMessageAsync("+1234567890", "Hello", TestContext.Current.CancellationToken));

        Assert.Multiple(
            () => Assert.Equal(HttpStatusCode.BadRequest, exception.HttpStatusCode),
            () => Assert.Equal("boom from server", exception.Message),
            () => Assert.Null(exception.InnerException),
            () => Assert.Same(exception, Assert.Single(published)));
    }

    [Theory(Timeout = 5000)]
    [InlineData(HttpStatusCode.NotFound, "")]
    [InlineData(HttpStatusCode.InternalServerError, "<html>oops</html>")]
    [InlineData(HttpStatusCode.BadGateway, "{}")]
    [InlineData(HttpStatusCode.Conflict, """{"error":"  "}""")]
    public async Task SendRequestAsync_OnErrorWithoutServerMessage_UsesStatusLineAsMessage(
        HttpStatusCode statusCode, string body)
    {
        var handler = StubHttpMessageHandler.Json(body, statusCode);
        using var client = CreateClient(handler);

        var exception = await Assert.ThrowsAsync<RequestException>(() =>
            client.GetAboutAsync(TestContext.Current.CancellationToken));

        Assert.Multiple(
            () => Assert.Equal(statusCode, exception.HttpStatusCode),
            () => Assert.Equal($"Bot API request failed with status code {(int)statusCode} ({statusCode})",
                exception.Message));
    }

    [Fact(Timeout = 5000)]
    public async Task SendRequestAsync_OnTypedRequestWithError_DoesNotReturnNullOrThrowNullReference()
    {
        var handler = StubHttpMessageHandler.Json("""{"error":"no such group"}""", HttpStatusCode.NotFound);
        using var client = CreateClient(handler);

        var exception = await Assert.ThrowsAsync<RequestException>(() =>
            client.GetGroupAsync("group-1", TestContext.Current.CancellationToken));

        Assert.Multiple(
            () => Assert.Equal(HttpStatusCode.NotFound, exception.HttpStatusCode),
            () => Assert.Equal("no such group", exception.Message));
    }

    [Fact(Timeout = 5000)]
    public async Task SendMessageAsync_OnTransportError_ThrowsRequestExceptionWithInnerException()
    {
        var transportError = new HttpRequestException("connection refused");
        using var client = CreateClient(StubHttpMessageHandler.Throwing(transportError));
        var published = new List<Exception>();
        using var subscription = client.OnException.Subscribe(published.Add);

        var exception = await Assert.ThrowsAsync<RequestException>(() =>
            client.SendMessageAsync("+1234567890", "Hello", TestContext.Current.CancellationToken));

        Assert.Multiple(
            () => Assert.Equal("connection refused", exception.Message),
            () => Assert.Null(exception.HttpStatusCode),
            () => Assert.Same(transportError, exception.InnerException),
            () => Assert.Same(exception, Assert.Single(published)));
    }

    [Fact(Timeout = 5000)]
    public async Task SendMessageAsync_OnTimeout_ThrowsRequestExceptionWithInnerException()
    {
        var timeout = new TaskCanceledException("timed out", new TimeoutException());
        using var client = CreateClient(StubHttpMessageHandler.Throwing(timeout));

        var exception = await Assert.ThrowsAsync<RequestException>(() =>
            client.SendMessageAsync("+1234567890", "Hello", TestContext.Current.CancellationToken));

        Assert.Multiple(
            () => Assert.Equal("Bot API Request timed out", exception.Message),
            () => Assert.Same(timeout, exception.InnerException));
    }

    [Fact(Timeout = 5000)]
    public async Task SendMessageAsync_WhenCallerCancels_ThrowsOperationCanceledExceptionAndPublishesNothing()
    {
        var handler = new StubHttpMessageHandler((_, token) => Task.FromCanceled<HttpResponseMessage>(token));
        using var client = CreateClient(handler);
        using var cts = CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken);
        await cts.CancelAsync();
        var published = new List<Exception>();
        using var subscription = client.OnException.Subscribe(published.Add);

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            client.SendMessageAsync("+1234567890", "Hello", cts.Token));

        Assert.Empty(published);
    }

    [Fact(Timeout = 5000)]
    public async Task SendRequestAsync_OnInvalidJsonInSuccessResponse_ThrowsRequestExceptionWithStatusCode()
    {
        var handler = StubHttpMessageHandler.Json("not json", HttpStatusCode.Created);
        using var client = CreateClient(handler);
        var published = new List<Exception>();
        using var subscription = client.OnException.Subscribe(published.Add);

        var exception = await Assert.ThrowsAsync<RequestException>(() =>
            client.SendMessageAsync("+1234567890", "Hello", TestContext.Current.CancellationToken));

        Assert.Multiple(
            () => Assert.Equal(HttpStatusCode.Created, exception.HttpStatusCode),
            () => Assert.Equal("Bot API response could not be deserialized", exception.Message),
            () => Assert.IsAssignableFrom<JsonException>(exception.InnerException),
            () => Assert.Same(exception, Assert.Single(published)));
    }

    [Fact(Timeout = 5000)]
    public async Task SetTrustModeAsync_On204_CompletesWithoutReadingABody()
    {
        var handler = StubHttpMessageHandler.Status(HttpStatusCode.NoContent);
        using var client = CreateClient(handler);

        await client.SetTrustModeAsync("always", TestContext.Current.CancellationToken);

        var request = Assert.Single(handler.Requests);
        Assert.Multiple(
            () => Assert.Equal(HttpMethod.Post, request.Method),
            () => Assert.Equal($"{BaseUrl}/v1/configuration/+1234567890/settings", request.Uri),
            () => Assert.Equal("""{"trust_mode":"always"}""", request.Body));
    }

    [Theory(Timeout = 5000)]
    [InlineData(HttpStatusCode.NoContent)]
    [InlineData(HttpStatusCode.OK)]
    [InlineData(HttpStatusCode.Created)]
    public async Task SendRequestAsync_OnEmptyBodyForTypedRequest_ThrowsRequestException(HttpStatusCode statusCode)
    {
        var handler = StubHttpMessageHandler.Status(statusCode);
        using var client = CreateClient(handler);
        var published = new List<Exception>();
        using var subscription = client.OnException.Subscribe(published.Add);

        var exception = await Assert.ThrowsAsync<RequestException>(() =>
            client.GetAboutAsync(TestContext.Current.CancellationToken));

        Assert.Multiple(
            () => Assert.Equal(statusCode, exception.HttpStatusCode),
            () => Assert.Equal("Bot API answered without a response body although one was expected", exception.Message),
            () => Assert.Same(exception, Assert.Single(published)));
    }

    [Fact(Timeout = 5000)]
    public async Task SendRequestAsync_OnNoContentForListRequest_ThrowsRequestException()
    {
        using var client = CreateClient(StubHttpMessageHandler.Status(HttpStatusCode.NoContent));

        var exception = await Assert.ThrowsAsync<RequestException>(() =>
            client.GetAccountsAsync(TestContext.Current.CancellationToken));

        Assert.Equal(HttpStatusCode.NoContent, exception.HttpStatusCode);
    }

    [Fact(Timeout = 5000)]
    public async Task SendRequestAsync_OnJsonNullForTypedRequest_ThrowsRequestException()
    {
        using var client = CreateClient(StubHttpMessageHandler.Json("null"));

        var exception = await Assert.ThrowsAsync<RequestException>(() =>
            client.GetAboutAsync(TestContext.Current.CancellationToken));

        Assert.Multiple(
            () => Assert.Equal(HttpStatusCode.OK, exception.HttpStatusCode),
            () => Assert.Equal("Bot API answered with a null response body although one was expected", exception.Message));
    }

    [Theory(Timeout = 5000)]
    [InlineData(HttpStatusCode.NoContent, true)]
    [InlineData(HttpStatusCode.OK, true)]
    [InlineData(HttpStatusCode.InternalServerError, false)]
    [InlineData(HttpStatusCode.ServiceUnavailable, false)]
    public async Task IsHealthyAsync_ReflectsStatusCode(HttpStatusCode statusCode, bool expected)
    {
        using var client = CreateClient(StubHttpMessageHandler.Status(statusCode));

        var healthy = await client.IsHealthyAsync(TestContext.Current.CancellationToken);

        Assert.Equal(expected, healthy);
    }

    [Fact(Timeout = 5000)]
    public async Task IsHealthyAsync_OnTransportError_ReturnsFalse()
    {
        using var client = CreateClient(StubHttpMessageHandler.Throwing(new HttpRequestException("down")));

        var healthy = await client.IsHealthyAsync(TestContext.Current.CancellationToken);

        Assert.False(healthy);
    }

    [Fact(Timeout = 5000)]
    public async Task GetGroupAvatarAsync_On404_ReturnsEmptyArray()
    {
        using var client = CreateClient(StubHttpMessageHandler.Json("""{"error":"no avatar"}""", HttpStatusCode.NotFound));

        var avatar = await client.GetGroupAvatarAsync("group-1", TestContext.Current.CancellationToken);

        Assert.Empty(avatar);
    }

    [Fact(Timeout = 5000)]
    public async Task GetContactAvatarAsync_On500_ThrowsRequestException()
    {
        using var client = CreateClient(StubHttpMessageHandler.Json("""{"error":"broken"}""", HttpStatusCode.InternalServerError));

        var exception = await Assert.ThrowsAsync<RequestException>(() =>
            client.GetContactAvatarAsync("uuid-1", TestContext.Current.CancellationToken));

        Assert.Multiple(
            () => Assert.Equal(HttpStatusCode.InternalServerError, exception.HttpStatusCode),
            () => Assert.Equal("broken", exception.Message));
    }

    [Fact(Timeout = 5000)]
    public async Task RemoveUsernameAsync_On204_SendsDeleteWithoutBodyAndCompletes()
    {
        var handler = StubHttpMessageHandler.Status(HttpStatusCode.NoContent);
        using var client = CreateClient(handler);

        await client.RemoveUsernameAsync(TestContext.Current.CancellationToken);

        var request = Assert.Single(handler.Requests);
        Assert.Multiple(
            () => Assert.Equal(HttpMethod.Delete, request.Method),
            () => Assert.Equal($"{BaseUrl}/v1/accounts/+1234567890/username", request.Uri),
            () => Assert.Null(request.Body));
    }
}
