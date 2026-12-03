using System.Net;
using System.Text.Json;
using Signal.Bot.IntegrationTests.Utils;
using Signal.Bot.Serialization;
using Signal.Bot.Types;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;

namespace Signal.Bot.IntegrationTests.Extensions;

public class PollTests : IntegrationTestBase
{
    [Fact(Timeout = 5000)]
    public async Task AddPoll_ShouldReturnPollResponse()
    {
        // Arrange
        var pollResponse = new PollResponse { Timestamp = new DateTime(2025, 1, 15, 10, 30, 0, DateTimeKind.Utc) };
        var json = JsonSerializer.Serialize(pollResponse, JsonBotAPI.Options);
        _mockServer
            .Given(Request.Create()
                .WithPath(path => path.Contains("/polls") && !path.Contains("/vote"))
                .UsingPost())
            .RespondWith(Response.Create()
                .WithStatusCode(HttpStatusCode.Created)
                .WithHeader("Content-Type", "application/json")
                .WithBody(json));

        // Act
        var result = await _client.AddPollAsync(
            allowMultipleSelections: false,
            answers: ["Yes", "No"],
            question: "Do you agree?",
            recipient: RecipientNumber,
            cancellationToken: TestContext.Current.CancellationToken);

        // Assert
        Assert.NotNull(result);
        Assert.Single(_mockServer.LogEntries);
    }

    [Fact(Timeout = 5000)]
    public async Task ClosePoll_ShouldSucceed()
    {
        // Arrange
        var timestamp = new DateTime(2025, 1, 15, 10, 30, 0, DateTimeKind.Utc);
        _mockServer
            .Given(Request.Create()
                .WithPath(path => path.Contains("/polls") && !path.Contains("/vote"))
                .UsingDelete())
            .RespondWith(Response.Create()
                .WithStatusCode(HttpStatusCode.OK));

        // Act
        await _client.ClosePollAsync(timestamp, RecipientNumber,
            cancellationToken: TestContext.Current.CancellationToken);

        // Assert
        Assert.Single(_mockServer.LogEntries);
    }

    [Fact(Timeout = 5000)]
    public async Task VotePoll_ShouldSucceed()
    {
        // Arrange
        var timestamp = new DateTime(2025, 1, 15, 10, 30, 0, DateTimeKind.Utc);
        _mockServer
            .Given(Request.Create()
                .WithPath(path => path.Contains("/polls") && path.EndsWith("/vote"))
                .UsingPost())
            .RespondWith(Response.Create()
                .WithStatusCode(HttpStatusCode.OK));

        // Act
        await _client.VotePollAsync(RecipientNumber, timestamp, RecipientNumber,
            selectedAnswers: [0],
            cancellationToken: TestContext.Current.CancellationToken);

        // Assert
        Assert.Single(_mockServer.LogEntries);
    }
}
