using System.Net;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using R3;
using Signal.Bot.Exceptions;
using Signal.Bot.UnitTests.Utils;

namespace Signal.Bot.UnitTests.Extensions;

public class SendMessageTests : BotTestBase
{
    private const string RecipientNumber = "+0987654321";

    [Fact(Timeout = 5000)]
    public async Task SendMessageAsync_WithValidMessageAndRecipient_ShouldCallHttpClient()
    {
        // Arrange
        const string message = "Hello World";
        SetupJsonResponse("""{"timestamp":1700000000000}""", HttpStatusCode.Created);

        // Act
        await _client.SendMessageAsync(message, RecipientNumber,
            cancellationToken: TestContext.Current.CancellationToken);

        // Assert
        await _httpClientMock
            .Received(1)
            .SendAsync(
                Arg.Is<HttpRequestMessage>(req =>
                    req.Method == HttpMethod.Post &&
                    req.RequestUri!.ToString().Contains("v2/send")),
                Arg.Any<CancellationToken>());
    }

    [Fact(Timeout = 5000)]
    public async Task SendMessageAsync_WithMultipleRecipients_ShouldCallHttpClientOnce()
    {
        // Arrange
        var recipients = new[] { "+1111111111", "+2222222222", "+3333333333" };
        SetupJsonResponse("""{"timestamp":1700000000000}""", HttpStatusCode.Created);

        // Act
        await _client.SendMessageAsync(
            builder => builder
                .WithRecipients(recipients)
                .WithMessage("Broadcast message"),
            cancellationToken: TestContext.Current.CancellationToken);

        // Assert
        await _httpClientMock.Received(1).SendAsync(
            Arg.Any<HttpRequestMessage>(),
            Arg.Any<CancellationToken>());
    }

    [Fact(Timeout = 5000)]
    public async Task SendMessageAsync_WithNullMessage_ShouldThrowArgumentNullException()
    {
        // Act & Assert
        await Assert.ThrowsAsync<ArgumentNullException>(() =>
            _client.SendMessageAsync(null!, RecipientNumber,
                cancellationToken: TestContext.Current.CancellationToken));
    }

    [Theory(Timeout = 5000)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("\t")]
    public async Task SendMessageAsync_WithEmptyMessage_ShouldThrowArgumentException(string message)
    {
        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() =>
            _client.SendMessageAsync(message, RecipientNumber,
                cancellationToken: TestContext.Current.CancellationToken));
    }

    [Fact(Timeout = 5000)]
    public async Task SendMessageAsync_WithUnicodeCharacters_ShouldCallHttpClient()
    {
        // Arrange
        const string message = "Hello! 你好 🎉 @#$%^&*()";
        SetupJsonResponse("""{"timestamp":1700000000000}""", HttpStatusCode.Created);

        // Act
        await _client.SendMessageAsync(message, RecipientNumber,
            cancellationToken: TestContext.Current.CancellationToken);

        // Assert
        await _httpClientMock.Received(1).SendAsync(
            Arg.Any<HttpRequestMessage>(),
            Arg.Any<CancellationToken>());
    }

    [Fact(Timeout = 5000)]
    public async Task SendMessageAsync_WithVeryLongMessage_ShouldCallHttpClient()
    {
        // Arrange
        var longMessage = new string('A', 5000);
        SetupJsonResponse("""{"timestamp":1700000000000}""", HttpStatusCode.Created);

        // Act
        await _client.SendMessageAsync(longMessage, RecipientNumber,
            cancellationToken: TestContext.Current.CancellationToken);

        // Assert
        await _httpClientMock.Received(1).SendAsync(
            Arg.Any<HttpRequestMessage>(),
            Arg.Any<CancellationToken>());
    }

    [Fact(Timeout = 5000)]
    public async Task SendMessageAsync_WithCancellationToken_ShouldPassTokenToHttpClient()
    {
        // Arrange
        SetupJsonResponse("""{"timestamp":1700000000000}""", HttpStatusCode.Created);

        // Act
        await _client.SendMessageAsync("Test", RecipientNumber, TestContext.Current.CancellationToken);

        // Assert
        await _httpClientMock.Received(1).SendAsync(
            Arg.Any<HttpRequestMessage>(),
            Arg.Any<CancellationToken>());
    }

    [Fact(Timeout = 5000)]
    public async Task SendMessageAsync_WithAlreadyCancelledToken_ShouldThrowOperationCanceledException()
    {
        // Arrange
        using var cts = CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken);
        await cts.CancelAsync();
        _httpClientMock
            .SendAsync(Arg.Any<HttpRequestMessage>(), Arg.Any<CancellationToken>())
            .Returns(call => Task.FromCanceled<HttpResponseMessage>(call.Arg<CancellationToken>()));

        var published = new List<Exception>();
        using var subscription = _client.OnException.Subscribe(ex => published.Add(ex));

        // Act
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            _client.SendMessageAsync("Test", RecipientNumber, cts.Token));

        // Assert: a cancellation requested by the caller is not an API failure and is not published
        Assert.Empty(published);
    }

    [Theory(Timeout = 5000)]
    [InlineData(HttpStatusCode.Created)]
    [InlineData(HttpStatusCode.Accepted)]
    public async Task SendMessageAsync_WithSuccessStatusCodes_ShouldSucceed(HttpStatusCode statusCode)
    {
        // Arrange
        SetupJsonResponse("""{"timestamp":1700000000000}""", statusCode);

        // Act
        await _client.SendMessageAsync("Test", RecipientNumber,
            cancellationToken: TestContext.Current.CancellationToken);

        // Assert
        await _httpClientMock.Received(1).SendAsync(
            Arg.Any<HttpRequestMessage>(),
            Arg.Any<CancellationToken>());
    }

    [Theory(Timeout = 5000)]
    [InlineData("+1-234-567-8900")]
    [InlineData("+49 170 1234567")]
    [InlineData("+33123456789")]
    public async Task SendMessageAsync_WithDifferentPhoneNumberFormats_ShouldCallHttpClient(string phoneNumber)
    {
        // Arrange
        SetupJsonResponse("""{"timestamp":1700000000000}""", HttpStatusCode.Created);

        // Act
        await _client.SendMessageAsync("Test", phoneNumber,
            cancellationToken: TestContext.Current.CancellationToken);

        // Assert
        await _httpClientMock.Received(1).SendAsync(
            Arg.Any<HttpRequestMessage>(),
            Arg.Any<CancellationToken>());
    }

    [Fact(Timeout = 5000)]
    public async Task SendMessageAsync_WithHttpException_ThrowsRequestExceptionWithInnerException()
    {
        var transportError = new HttpRequestException("connection refused");
        _httpClientMock
            .SendAsync(Arg.Any<HttpRequestMessage>(), Arg.Any<CancellationToken>())
            .ThrowsAsync(transportError);

        var published = new List<Exception>();
        using var subscription = _client.OnException.Subscribe(ex => published.Add(ex));

        var exception = await Assert.ThrowsAsync<RequestException>(() =>
            _client.SendMessageAsync("+1234567890", "Test message",
                cancellationToken: TestContext.Current.CancellationToken));

        Assert.Multiple(
            () => Assert.Equal("connection refused", exception.Message),
            () => Assert.Null(exception.HttpStatusCode),
            () => Assert.Same(transportError, exception.InnerException),
            () => Assert.Same(exception, Assert.Single(published)));
    }

    [Fact(Timeout = 5000)]
    public async Task SendMessageAsync_MultipleCallsInParallel_AllSucceed()
    {
        SetupJsonResponse("""{"timestamp":1700000000000}""", HttpStatusCode.Created);

        var tasks = Enumerable.Range(1, 5)
            .Select(i => _client.SendMessageAsync($"+123456789{i}", $"Message {i}", TestContext.Current.CancellationToken))
            .ToList();

        await Task.WhenAll(tasks);

        await _httpClientMock.Received(5).SendAsync(Arg.Any<HttpRequestMessage>(), Arg.Any<CancellationToken>());
    }

    [Fact(Timeout = 5000)]
    public async Task SendMessageAsync_WithSpecialCharactersInMessage_CallsHttpClient()
    {
        const string message = "Hello! 你好 🎉 @#$%^&*()";
        SetupJsonResponse("""{"timestamp":1700000000000}""", HttpStatusCode.Created);

        await _client.SendMessageAsync("+1234567890", message,
            cancellationToken: TestContext.Current.CancellationToken);

        await _httpClientMock.Received(1).SendAsync(Arg.Any<HttpRequestMessage>(), Arg.Any<CancellationToken>());
    }

    [Fact(Timeout = 5000)]
    public async Task SendMessageAsync_WithVeryLongMessage_CallsHttpClient()
    {
        var message = new string('a', 5000);
        SetupJsonResponse("""{"timestamp":1700000000000}""", HttpStatusCode.Created);

        await _client.SendMessageAsync("+1234567890", message,
            cancellationToken: TestContext.Current.CancellationToken);

        await _httpClientMock.Received(1).SendAsync(Arg.Any<HttpRequestMessage>(), Arg.Any<CancellationToken>());
    }

    [Fact(Timeout = 5000)]
    public async Task SendMessageAsync_WithPhoneNumberVariants_CallsHttpClient()
    {
        SetupJsonResponse("""{"timestamp":1700000000000}""", HttpStatusCode.Created);

        await _client.SendMessageAsync("+1-234-567-8900", "Message",
            cancellationToken: TestContext.Current.CancellationToken);

        await _httpClientMock.Received(1).SendAsync(Arg.Any<HttpRequestMessage>(), Arg.Any<CancellationToken>());
    }
}
