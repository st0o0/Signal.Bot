using System.Net;
using System.Text.Json;
using Signal.Bot.IntegrationTests.Utils;
using Signal.Bot.Types;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;

namespace Signal.Bot.IntegrationTests.Extensions;

public class AccountTests : IntegrationTestBase
{
    [Fact(Timeout = 5000)]
    public async Task GetAccounts_ShouldReturnList()
    {
        // Arrange
        var accounts = new[] { BotNumber };
        _mockServer
            .Given(Request.Create()
                .WithPath("/v1/accounts")
                .UsingGet())
            .RespondWith(Response.Create()
                .WithStatusCode(HttpStatusCode.OK)
                .WithBodyAsJson(accounts));

        // Act
        var result = await _client.GetAccountsAsync(cancellationToken: TestContext.Current.CancellationToken);

        // Assert
        Assert.Contains(BotNumber, result);
    }

    [Fact(Timeout = 5000)]
    public async Task SetPin_ShouldSucceed()
    {
        // Arrange
        const string pin = "1234";
        _mockServer
            .Given(Request.Create()
                .WithPath(MockPath($"/v1/accounts/{BotNumber}/pin"))
                .UsingPost())
            .RespondWith(Response.Create()
                .WithStatusCode(HttpStatusCode.OK));

        // Act
        await _client.SetPinAsync(pin, cancellationToken: TestContext.Current.CancellationToken);

        // Assert
        Assert.Single(_mockServer.LogEntries);
    }

    [Fact(Timeout = 5000)]
    public async Task SetUsername_ShouldReturnResult()
    {
        // Arrange
        const string username = "testuser";
        var expected = new SetUsername { Username = username, UsernameLink = "link" };
        var json = JsonSerializer.Serialize(expected);
        _mockServer
            .Given(Request.Create()
                .WithPath(path => path.Contains("/username"))
                .UsingPost())
            .RespondWith(Response.Create()
                .WithStatusCode(HttpStatusCode.OK)
                .WithHeader("Content-Type", "application/json")
                .WithBody(json));

        // Act
        var result = await _client.SetUsernameAsync(username, cancellationToken: TestContext.Current.CancellationToken);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(username, result.Username);
    }

    [Fact(Timeout = 5000)]
    public async Task GetQrCodeLink_SendsQueryParametersAndReturnsPngBytes()
    {
        // Arrange
        byte[] expectedPng = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0xFF, 0x00];
        _mockServer
            .Given(Request.Create()
                .WithPath("/v1/qrcodelink")
                .WithParam("device_name", "test device")
                .WithParam("qrcode_version", "10")
                .UsingGet())
            .RespondWith(Response.Create()
                .WithStatusCode(HttpStatusCode.OK)
                .WithHeader("Content-Type", "image/png")
                .WithBody(expectedPng));

        // Act
        var result =
            await _client.GetQrCodeLinkAsync("test device", cancellationToken: TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal(expectedPng, result);
    }
}
