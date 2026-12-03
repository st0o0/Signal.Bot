using System.Net;
using Signal.Bot.IntegrationTests.Utils;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;

namespace Signal.Bot.IntegrationTests.Extensions;

public class AccountExtendedTests : IntegrationTestBase
{
    [Fact(Timeout = 5000)]
    public async Task RemovePin_ShouldSucceed()
    {
        // Arrange
        _mockServer
            .Given(Request.Create()
                .WithPath(path => path.Contains("/accounts") && path.EndsWith("/pin"))
                .UsingDelete())
            .RespondWith(Response.Create()
                .WithStatusCode(HttpStatusCode.OK));

        // Act
        await _client.RemovePinAsync(cancellationToken: TestContext.Current.CancellationToken);

        // Assert
        Assert.Single(_mockServer.LogEntries);
    }

    [Fact(Timeout = 5000)]
    public async Task RateLimitChallenge_ShouldSucceed()
    {
        // Arrange
        _mockServer
            .Given(Request.Create()
                .WithPath(path => path.Contains("/accounts") && path.Contains("/rate-limit-challenge"))
                .UsingPost())
            .RespondWith(Response.Create()
                .WithStatusCode(HttpStatusCode.OK));

        // Act
        await _client.RateLimitChallengeAsync("challenge-token", "captcha-value",
            cancellationToken: TestContext.Current.CancellationToken);

        // Assert
        Assert.Single(_mockServer.LogEntries);
    }

    [Fact(Timeout = 5000)]
    public async Task UpdateAccountSettings_ShouldSucceed()
    {
        // Arrange
        _mockServer
            .Given(Request.Create()
                .WithPath(path => path.Contains("/accounts") && path.EndsWith("/settings"))
                .UsingPut())
            .RespondWith(Response.Create()
                .WithStatusCode(HttpStatusCode.OK));

        // Act
        await _client.UpdateAccountSettingsAsync(discoverableByNumber: false, shareNumber: false,
            cancellationToken: TestContext.Current.CancellationToken);

        // Assert
        Assert.Single(_mockServer.LogEntries);
    }

    [Fact(Timeout = 5000)]
    public async Task RemoveUsername_ShouldSucceed()
    {
        // Arrange
        _mockServer
            .Given(Request.Create()
                .WithPath(path => path.Contains("/accounts") && path.EndsWith("/username"))
                .UsingDelete())
            .RespondWith(Response.Create()
                .WithStatusCode(HttpStatusCode.OK)
                .WithHeader("Content-Type", "application/json")
                .WithBody("{}"));

        // Act
        await _client.RemoveUsernameAsync(cancellationToken: TestContext.Current.CancellationToken);

        // Assert
        Assert.Single(_mockServer.LogEntries);
    }
}
