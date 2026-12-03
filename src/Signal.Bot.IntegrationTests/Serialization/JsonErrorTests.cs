using System.Net;
using Signal.Bot.Exceptions;
using Signal.Bot.IntegrationTests.Utils;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;

namespace Signal.Bot.IntegrationTests.Serialization;

public class JsonErrorTests : IntegrationTestBase
{
    [Fact(Timeout = 5000)]
    public async Task ApiReturnsInvalidJson_ShouldThrowRequestException()
    {
        // Arrange
        _mockServer
            .Given(Request.Create()
                .WithPath("/v2/send")
                .UsingPost())
            .RespondWith(Response.Create()
                .WithStatusCode(HttpStatusCode.Created)
                .WithBody("invalid { json"));

        // Act
        var exception = await Assert.ThrowsAsync<RequestException>(() => _client.SendMessageAsync("Test", RecipientNumber,
            cancellationToken: TestContext.Current.CancellationToken));

        // Assert
        Assert.Multiple(
            () => Assert.Equal(HttpStatusCode.Created, exception.HttpStatusCode),
            () => Assert.Equal("Bot API response could not be deserialized", exception.Message),
            () => Assert.IsAssignableFrom<System.Text.Json.JsonException>(exception.InnerException));
    }

    [Fact(Timeout = 5000)]
    public async Task ApiReturnsEmptyBody_WhenExpectingJson_ShouldThrowRequestException()
    {
        // Arrange
        _mockServer
            .Given(Request.Create()
                .WithPath("/v2/send")
                .UsingPost())
            .RespondWith(Response.Create()
                .WithStatusCode(HttpStatusCode.Created)
                .WithBody(""));

        // Act
        var exception = await Assert.ThrowsAsync<Signal.Bot.Exceptions.RequestException>(() =>
            _client.SendMessageAsync("Test", RecipientNumber,
                cancellationToken: TestContext.Current.CancellationToken));

        // Assert
        Assert.Multiple(
            () => Assert.Equal(HttpStatusCode.Created, exception.HttpStatusCode),
            () => Assert.Equal("Bot API answered without a response body although one was expected", exception.Message));
    }

    [Fact(Timeout = 5000)]
    public async Task ApiReturnsUnexpectedJsonStructure_ShouldHandleOrThrow()
    {
        // Arrange
        _mockServer
            .Given(Request.Create()
                .WithPath("/v2/send")
                .UsingPost())
            .RespondWith(Response.Create()
                .WithStatusCode(HttpStatusCode.Created)
                .WithBodyAsJson(new { unexpected = "structure" }));

        // Act
        var result = await _client.SendMessageAsync("Test", RecipientNumber,
            cancellationToken: TestContext.Current.CancellationToken);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(default, result.Timestamp);
    }
}

