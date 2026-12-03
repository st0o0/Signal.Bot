using System.Net;
using Signal.Bot.IntegrationTests.Utils;
using WireMock.Matchers;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;

namespace Signal.Bot.IntegrationTests.Extensions;

public class ReactionTests : IntegrationTestBase
{
    [Fact(Timeout = 5000)]
    public async Task AddReaction_ShouldSucceed()
    {
        // Arrange
        const string reaction = "👍";
        var timestamp = new DateTime(2025, 1, 15, 10, 30, 0, DateTimeKind.Utc);

        _mockServer
            .Given(Request.Create()
                .WithPath("/v1/reactions/*")
                .UsingPost()
                .WithBody(new JsonMatcher(new
                {
                    reaction,
                    recipient = RecipientNumber,
                    target_author = RecipientNumber,
                    timestamp = (long)timestamp.Subtract(DateTime.UnixEpoch).TotalMilliseconds
                })))
            .RespondWith(Response.Create()
                .WithStatusCode(HttpStatusCode.Created)
                .WithBody("{}"));

        // Act
        await _client.AddReactionAsync(reaction, RecipientNumber, RecipientNumber, timestamp,
            cancellationToken: TestContext.Current.CancellationToken);

        // Assert
        Assert.Single(_mockServer.LogEntries);
    }

    [Fact(Timeout = 5000)]
    public async Task RemoveReaction_ShouldSucceed()
    {
        // Arrange
        const string reaction = "👍";

        _mockServer
            .Given(Request.Create()
                .WithPath("/v1/reactions/*")
                .UsingDelete())
            .RespondWith(Response.Create()
                .WithStatusCode(HttpStatusCode.NoContent));

        // Act
        await _client.RemoveReactionAsync(reaction, RecipientNumber, RecipientNumber,
            new DateTime(2025, 1, 15, 10, 30, 0, DateTimeKind.Utc), cancellationToken: TestContext.Current.CancellationToken);

        // Assert
        Assert.Single(_mockServer.LogEntries);
    }
}

