using System.Net;
using Signal.Bot.IntegrationTests.Utils;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;

namespace Signal.Bot.IntegrationTests.Extensions;

public class TypingIndicatorTests : IntegrationTestBase
{
    [Fact(Timeout = 5000)]
    public async Task SetTypingIndicator_StartTyping_ShouldUsePut()
    {
        // Arrange
        _mockServer
            .Given(Request.Create()
                .WithPath(MockPath($"/v1/typing-indicator/{BotNumber}"))
                .UsingPut())
            .RespondWith(Response.Create()
                .WithStatusCode(HttpStatusCode.Created)
                .WithBody("{}"));

        // Act
        await _client.SetTypingIndicatorAsync(recipient: RecipientNumber, isTyping: true,
            cancellationToken: TestContext.Current.CancellationToken);

        // Assert
        Assert.Single(_mockServer.LogEntries);
    }

    [Fact(Timeout = 5000)]
    public async Task SetTypingIndicator_StopTyping_ShouldUseDelete()
    {
        // Arrange
        _mockServer
            .Given(Request.Create()
                .WithPath(MockPath($"/v1/typing-indicator/{BotNumber}"))
                .UsingDelete())
            .RespondWith(Response.Create()
                .WithStatusCode(HttpStatusCode.NoContent));

        // Act
        await _client.SetTypingIndicatorAsync(recipient: RecipientNumber, isTyping: false,
            cancellationToken: TestContext.Current.CancellationToken);

        // Assert
        Assert.Single(_mockServer.LogEntries);
    }
}

