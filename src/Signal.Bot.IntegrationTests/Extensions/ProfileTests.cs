using System.Net;
using Signal.Bot.IntegrationTests.Utils;
using WireMock.Matchers;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;

namespace Signal.Bot.IntegrationTests.Extensions;

public class ProfileTests : IntegrationTestBase
{
    [Fact(Timeout = 5000)]
    public async Task UpdateProfile_ShouldSucceed()
    {
        // Arrange
        const string name = "Bot Name";
        const string about = "I am a bot";

        _mockServer
            .Given(Request.Create()
                .WithPath(MockPath($"/v1/profiles/{BotNumber}"))
                .UsingPut()
                .WithBody(new JsonMatcher(new
                {
                    name,
                    about
                })))
            .RespondWith(Response.Create()
                .WithStatusCode(HttpStatusCode.OK)
                .WithBody("{}"));

        // Act
        await _client.UpdateProfileAsync(name: name, about: about,
            cancellationToken: TestContext.Current.CancellationToken);

        // Assert
        Assert.Single(_mockServer.LogEntries);
    }

    [Fact(Timeout = 5000)]
    public async Task UpdateProfile_WithAvatar_ShouldSucceed()
    {
        // Arrange
        var avatar = new byte[] { 0x01, 0x02, 0x03 };

        _mockServer
            .Given(Request.Create()
                .WithPath(MockPath($"/v1/profiles/{BotNumber}"))
                .UsingPut())
            .RespondWith(Response.Create()
                .WithStatusCode(HttpStatusCode.OK)
                .WithBody("{}"));

        // Act
        await _client.UpdateProfileAsync(avatar: avatar,
            cancellationToken: TestContext.Current.CancellationToken);

        // Assert
        Assert.Single(_mockServer.LogEntries);
    }
}

