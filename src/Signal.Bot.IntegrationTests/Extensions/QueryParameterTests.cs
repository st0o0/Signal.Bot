using System.Net;
using Signal.Bot.IntegrationTests.Utils;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;

namespace Signal.Bot.IntegrationTests.Extensions;

public class QueryParameterTests : IntegrationTestBase
{
    [Fact(Timeout = 15000)]
    public async Task SearchNumbers_SendsPercentEncodedNumbersQuery()
    {
        // Arrange
        _mockServer
            .Given(Request.Create()
                .WithPath(path => path.Contains("/v1/search/"))
                .WithParam("numbers", "+491709876543", "+491701111111")
                .UsingGet())
            .RespondWith(Response.Create()
                .WithStatusCode(HttpStatusCode.OK)
                .WithHeader("Content-Type", "application/json")
                .WithBody("""[{"number":"+491709876543","registered":true},{"number":"+491701111111","registered":false}]"""));

        // Act
        var result = await _client.SearchNumbersAsync([RecipientNumber, "+491701111111"],
            cancellationToken: TestContext.Current.CancellationToken);

        // Assert
        var entry = Assert.Single(_mockServer.LogEntries);
        Assert.Multiple(
            () => Assert.Equal(2, result.Count),
            () => Assert.Equal("?numbers=%2B491709876543&numbers=%2B491701111111", entry.RequestMessage?.RawQuery),
            () => Assert.Null(entry.RequestMessage?.Body));
    }

    [Fact(Timeout = 15000)]
    public async Task GetRawDeviceLink_SendsDeviceNameAsQuery()
    {
        // Arrange
        _mockServer
            .Given(Request.Create()
                .WithPath("/v1/qrcodelink/raw")
                .WithParam("device_name", "my bot")
                .UsingGet())
            .RespondWith(Response.Create()
                .WithStatusCode(HttpStatusCode.OK)
                .WithHeader("Content-Type", "application/json")
                .WithBody("""{"device_link_uri":"sgnl://linkdevice?uuid=1"}"""));

        // Act
        var result = await _client.GetRawDeviceLinkAsync("my bot", TestContext.Current.CancellationToken);

        // Assert
        var entry = Assert.Single(_mockServer.LogEntries);
        Assert.Multiple(
            () => Assert.Equal("sgnl://linkdevice?uuid=1", result.DeviceLinkUri),
            () => Assert.Equal("?device_name=my%20bot", entry.RequestMessage?.RawQuery),
            () => Assert.Null(entry.RequestMessage?.Body));
    }

    [Fact(Timeout = 15000)]
    public async Task RemoveUsername_SendsDeleteWithoutBodyAndAcceptsNoContent()
    {
        // Arrange
        _mockServer
            .Given(Request.Create()
                .WithPath(path => path.EndsWith("/username"))
                .UsingDelete())
            .RespondWith(Response.Create().WithStatusCode(HttpStatusCode.NoContent));

        // Act
        await _client.RemoveUsernameAsync(TestContext.Current.CancellationToken);

        // Assert
        var entry = Assert.Single(_mockServer.LogEntries);
        Assert.Equal(string.Empty, entry.RequestMessage?.Body ?? string.Empty);
    }
}
