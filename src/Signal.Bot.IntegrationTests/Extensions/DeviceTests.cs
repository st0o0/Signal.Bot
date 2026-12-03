using System.Net;
using System.Text.Json;
using Signal.Bot.IntegrationTests.Utils;
using Signal.Bot.Serialization;
using Signal.Bot.Types;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;

namespace Signal.Bot.IntegrationTests.Extensions;

public class DeviceTests : IntegrationTestBase
{
    [Fact(Timeout = 15000)]
    public async Task GetDevices_ShouldReturnList()
    {
        // Arrange
        var devices = new List<Device> { new() { Id = 1, Name = "Phone" } };
        var json = JsonSerializer.Serialize(devices, JsonBotAPI.Options);
        _mockServer
            .Given(Request.Create()
                .WithPath(path => path.Contains("/devices"))
                .UsingGet())
            .RespondWith(Response.Create()
                .WithStatusCode(HttpStatusCode.OK)
                .WithHeader("Content-Type", "application/json")
                .WithBody(json));

        // Act
        var result = await _client.GetDevicesAsync(cancellationToken: TestContext.Current.CancellationToken);

        // Assert
        var item = Assert.Single(result);
        Assert.Multiple(
            () => Assert.Equal(1, item.Id),
            () => Assert.Equal("Phone", item.Name));
    }

    [Fact(Timeout = 15000)]
    public async Task AddDevice_ShouldSucceed()
    {
        // Arrange
        _mockServer
            .Given(Request.Create()
                .WithPath(path => path.Contains("/devices"))
                .UsingPost())
            .RespondWith(Response.Create()
                .WithStatusCode(HttpStatusCode.OK));

        // Act
        await _client.AddDeviceAsync("tsdevice:/?uuid=xxx",
            cancellationToken: TestContext.Current.CancellationToken);

        // Assert
        Assert.Single(_mockServer.LogEntries);
    }

    [Fact(Timeout = 15000)]
    public async Task RemoveDevice_ShouldSucceed()
    {
        // Arrange
        _mockServer
            .Given(Request.Create()
                .WithPath(path => path.Contains("/devices") && path.EndsWith("/1"))
                .UsingDelete())
            .RespondWith(Response.Create()
                .WithStatusCode(HttpStatusCode.OK));

        // Act
        await _client.RemoveDeviceAsync(1, cancellationToken: TestContext.Current.CancellationToken);

        // Assert
        Assert.Single(_mockServer.LogEntries);
    }

    [Fact(Timeout = 15000)]
    public async Task DeleteLocalData_ShouldSucceed()
    {
        // Arrange
        _mockServer
            .Given(Request.Create()
                .WithPath(path => path.Contains("/devices") && path.Contains("/local-data"))
                .UsingDelete())
            .RespondWith(Response.Create()
                .WithStatusCode(HttpStatusCode.OK));

        // Act
        await _client.DeleteLocalDataAsync(cancellationToken: TestContext.Current.CancellationToken);

        // Assert
        Assert.Single(_mockServer.LogEntries);
    }

    [Fact(Timeout = 15000)]
    public async Task GetRawDeviceLink_ShouldReturnLink()
    {
        // Arrange
        var link = new RawDeviceLink { DeviceLinkUri = "tsdevice:/?uuid=abc&pub_key=xyz" };
        var json = JsonSerializer.Serialize(link, JsonBotAPI.Options);
        _mockServer
            .Given(Request.Create()
                .WithPath("/v1/qrcodelink/raw")
                .UsingGet())
            .RespondWith(Response.Create()
                .WithStatusCode(HttpStatusCode.OK)
                .WithHeader("Content-Type", "application/json")
                .WithBody(json));

        // Act
        var result = await _client.GetRawDeviceLinkAsync("test-device",
            cancellationToken: TestContext.Current.CancellationToken);

        // Assert
        Assert.Multiple(
            () => Assert.NotNull(result),
            () => Assert.Equal("tsdevice:/?uuid=abc&pub_key=xyz", result!.DeviceLinkUri));
    }
}
