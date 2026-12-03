using System.Net;
using System.Text.Json;
using Signal.Bot.Exceptions;
using Signal.Bot.IntegrationTests.Utils;
using Signal.Bot.Serialization;
using Signal.Bot.Types;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;

namespace Signal.Bot.IntegrationTests.Extensions;

public class MessageTests : IntegrationTestBase
{
    [Fact(Timeout = 5000)]
    public async Task SendMessage_SimpleText_ShouldReturnTimestamp()
    {
        // Arrange
        var dateTime = new DateTimeOffset(2025, 1, 15, 10, 30, 0, TimeSpan.Zero);
        var timestamp = dateTime.ToUnixTimeMilliseconds();

        _mockServer
            .Given(Request.Create()
                .WithPath("/v2/send")
                .UsingPost())
            .RespondWith(Response.Create()
                .WithStatusCode(HttpStatusCode.Created)
                .WithHeader("Content-Type", "application/json")
                .WithBodyAsJson(new { timestamp }));

        // Act
        var result = await _client.SendMessageAsync("Hello World!", RecipientNumber,
            cancellationToken: TestContext.Current.CancellationToken);

        // Assert
        Assert.NotNull(result);

        var expectedLocal = DateTimeOffset.FromUnixTimeMilliseconds(timestamp).DateTime;
        Assert.InRange(result.Timestamp, expectedLocal.AddSeconds(-1), expectedLocal.AddSeconds(1));
    }

    [Theory(Timeout = 5000)]
    [InlineData(HttpStatusCode.BadRequest)]
    [InlineData(HttpStatusCode.Unauthorized)]
    [InlineData(HttpStatusCode.NotFound)]
    [InlineData(HttpStatusCode.TooManyRequests)]
    public async Task SendMessage_ApiErrors_ShouldThrowRequestException(HttpStatusCode statusCode)
    {
        // Arrange
        _mockServer
            .Given(Request.Create()
                .WithPath("/v2/send")
                .UsingPost())
            .RespondWith(Response.Create()
                .WithStatusCode(statusCode)
                .WithBodyAsJson(new { error = "Error occurred" }));

        // Act
        var exception = await Assert.ThrowsAsync<RequestException>(() => _client.SendMessageAsync("Test", RecipientNumber,
            cancellationToken: TestContext.Current.CancellationToken));

        // Assert
        Assert.Multiple(
            () => Assert.Equal(statusCode, exception.HttpStatusCode),
            () => Assert.Equal("Error occurred", exception.Message));
    }

    [Fact(Timeout = 5000)]
    public async Task SendMessage_UnicodeEmojis_ShouldHandleCorrectly()
    {
        // Arrange
        const string messageWithEmojis = "🎉🎊 Party! 😀😃 👍✌️";

        _mockServer
            .Given(Request.Create()
                .WithPath("/v2/send")
                .UsingPost())
            .RespondWith(Response.Create()
                .WithStatusCode(HttpStatusCode.Created)
                .WithBodyAsJson(new { timestamp = 123456 }));

        // Act
        await _client.SendMessageAsync(message: messageWithEmojis, recipient: RecipientNumber,
            cancellationToken: TestContext.Current.CancellationToken);

        // Assert
        var entry = Assert.Single(_mockServer.LogEntries);
        Assert.NotNull(entry.RequestMessage);
        Assert.NotNull(entry.RequestMessage.Body);
        var request = JsonSerializer.Deserialize(entry.RequestMessage.Body, JsonBotSerializerContext.Default.SendMessageRequest);
        Assert.Equal(messageWithEmojis, request!.Message);
    }

    [Fact(Timeout = 5000)]
    public async Task SendMessage_RightToLeftText_ShouldHandleCorrectly()
    {
        // Arrange
        const string rtlMessage = "مرحبا שלום";

        _mockServer
            .Given(Request.Create()
                .WithPath("/v2/send")
                .UsingPost())
            .RespondWith(Response.Create()
                .WithStatusCode(HttpStatusCode.Created)
                .WithBodyAsJson(new { timestamp = 123456 }));

        // Act
        await _client.SendMessageAsync(message: rtlMessage, recipient: RecipientNumber,
            cancellationToken: TestContext.Current.CancellationToken);

        // Assert
        var entry = Assert.Single(_mockServer.LogEntries);
        Assert.NotNull(entry.RequestMessage);
        Assert.NotNull(entry.RequestMessage.Body);
        var request = JsonSerializer.Deserialize(entry.RequestMessage.Body, JsonBotSerializerContext.Default.SendMessageRequest);
        Assert.Equal(rtlMessage, request!.Message);
    }

    [Fact(Timeout = 5000)]
    public async Task SendMessage_VeryLongMessage_ShouldSucceed()
    {
        // Arrange
        var longMessage = new string('A', 50000);

        _mockServer
            .Given(Request.Create()
                .WithPath("/v2/send")
                .UsingPost())
            .RespondWith(Response.Create()
                .WithStatusCode(HttpStatusCode.Created)
                .WithBodyAsJson(new { timestamp = 123456 }));

        // Act
        await _client.SendMessageAsync(message: longMessage, recipient: RecipientNumber,
            cancellationToken: TestContext.Current.CancellationToken);

        // Assert
        var entry = Assert.Single(_mockServer.LogEntries);
        Assert.NotNull(entry.RequestMessage);
        Assert.NotNull(entry.RequestMessage.Body);
        var request = JsonSerializer.Deserialize(entry.RequestMessage.Body, JsonBotSerializerContext.Default.SendMessageRequest);
        Assert.Equal(longMessage, request!.Message);
    }

    [Fact(Timeout = 5000)]
    public async Task SendMessage_ExtremelyLongMessage_ShouldThrowRequestException()
    {
        // Arrange
        var tooLongMessage = new string('A', 100000);

        _mockServer
            .Given(Request.Create()
                .WithPath("/v2/send")
                .UsingPost())
            .RespondWith(Response.Create()
                .WithStatusCode(HttpStatusCode.BadRequest)
                .WithBodyAsJson(new { error = "Message too long" }));

        // Act
        var exception = await Assert.ThrowsAsync<RequestException>(() => _client.SendMessageAsync(
            message: tooLongMessage, recipient: RecipientNumber,
            cancellationToken: TestContext.Current.CancellationToken));

        // Assert
        Assert.Multiple(
            () => Assert.Equal(HttpStatusCode.BadRequest, exception.HttpStatusCode),
            () => Assert.Equal("Message too long", exception.Message));
    }

    [Fact(Timeout = 5000)]
    public async Task SendMessage_RateLimited_ShouldThrowRequestException()
    {
        // Arrange
        _mockServer
            .Given(Request.Create()
                .WithPath("/v2/send")
                .UsingPost())
            .RespondWith(Response.Create()
                .WithStatusCode(HttpStatusCode.TooManyRequests)
                .WithHeader("Retry-After", "60")
                .WithBodyAsJson(new { error = "Rate limit exceeded" }));

        // Act
        var exception = await Assert.ThrowsAsync<RequestException>(() => _client.SendMessageAsync(
            message: "Rate limit test", recipient: RecipientNumber,
            cancellationToken: TestContext.Current.CancellationToken));

        // Assert
        Assert.Multiple(
            () => Assert.Equal(HttpStatusCode.TooManyRequests, exception.HttpStatusCode),
            () => Assert.Equal("Rate limit exceeded", exception.Message));
    }

    [Fact(Timeout = 5000)]
    public async Task RemoteDelete_ShouldSucceed()
    {
        // Arrange
        var timestamp = new DateTime(2025, 1, 15, 10, 30, 0, DateTimeKind.Utc);
        var acknowledged = new Acknowledged { Timestamp = timestamp };
        var json = JsonSerializer.Serialize(acknowledged, JsonBotAPI.Options);

        _mockServer
            .Given(Request.Create()
                .WithPath(path => path.Contains("/remote-delete"))
                .UsingDelete())
            .RespondWith(Response.Create()
                .WithStatusCode(HttpStatusCode.OK)
                .WithHeader("Content-Type", "application/json")
                .WithBody(json));

        // Act
        var result = await _client.RemoteDeleteAsync(RecipientNumber, timestamp, cancellationToken: TestContext.Current.CancellationToken);

        // Assert
        Assert.Multiple(
            () => Assert.NotNull(result),
            () => Assert.Single(_mockServer.LogEntries));
    }
}

