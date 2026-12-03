using System.Text.Json;
using NSubstitute;
using Signal.Bot.Serialization;
using Signal.Bot.Types;
using Signal.Bot.UnitTests.Utils;

namespace Signal.Bot.UnitTests.Extensions;

public class DeviceTests : BotTestBase
{
    [Fact(Timeout = 5000)]
    public async Task GetDevicesAsync_ValidRequest_CallsHttpClient()
    {
        // Arrange
        var devices = new List<Device>();
        var json = JsonSerializer.Serialize(devices);

        SetupJsonResponse(json);

        // Act
        var result = await _client.GetDevicesAsync(cancellationToken: TestContext.Current.CancellationToken);

        // Assert
        Assert.NotNull(result);
        await _httpClientMock
            .Received(1)
            .SendAsync(
                Arg.Is<HttpRequestMessage>(req =>
                    req.Method == HttpMethod.Get),
                Arg.Any<CancellationToken>());
    }

    [Fact(Timeout = 5000)]
    public async Task GetDevicesAsync_WithMultipleDevices_ReturnsCollection()
    {
        var devices = new List<Device>
        {
            new() { Name = "Device 1", Created = new DateTime(2025, 1, 15, 10, 30, 0, DateTimeKind.Utc).AddMinutes(1000) },
            new() { Name = "Device 2", Created = new DateTime(2025, 1, 15, 10, 30, 0, DateTimeKind.Utc).AddMinutes(2000) },
            new() { Name = "Device 3", Created = new DateTime(2025, 1, 15, 10, 30, 0, DateTimeKind.Utc).AddMinutes(3000) }
        };
        var json = JsonSerializer.Serialize(devices, JsonBotAPI.Options);

        SetupJsonResponse(json);

        var result = await _client.GetDevicesAsync(cancellationToken: TestContext.Current.CancellationToken);

        Assert.NotNull(result);
        Assert.Equal(3, result.Count);
    }

    [Fact(Timeout = 5000)]
    public async Task GetDevicesAsync_WithEmptyList_ReturnsEmptyCollection()
    {
        var devices = new List<Device>();
        var json = JsonSerializer.Serialize(devices);

        SetupJsonResponse(json);

        var result = await _client.GetDevicesAsync(cancellationToken: TestContext.Current.CancellationToken);

        Assert.NotNull(result);
        Assert.Empty(result);
    }

    [Fact(Timeout = 5000)]
    public async Task AddDeviceAsync_ValidUri_CallsHttpClient()
    {
        // Arrange
        SetupResponse();

        // Act
        await _client.AddDeviceAsync("device://uri", cancellationToken: TestContext.Current.CancellationToken);

        // Assert
        await _httpClientMock
            .Received(1)
            .SendAsync(
                Arg.Is<HttpRequestMessage>(req =>
                    req.Method == HttpMethod.Post),
                Arg.Any<CancellationToken>());
    }

    [Fact(Timeout = 5000)]
    public async Task UnregisterDeviceAsync_ValidRequest_CallsHttpClient()
    {
        // Arrange
        SetupResponse();

        // Act
        await _client.UnregisterDeviceAsync(cancellationToken: TestContext.Current.CancellationToken);

        // Assert
        await _httpClientMock
            .Received(1)
            .SendAsync(
                Arg.Is<HttpRequestMessage>(req =>
                    req.Method == HttpMethod.Post),
                Arg.Any<CancellationToken>());
    }

    [Fact(Timeout = 5000)]
    public async Task GetQrCodeLinkAsync_CallsHttpClient()
    {
        var png = new HttpResponseMessage(System.Net.HttpStatusCode.OK) { Content = new ByteArrayContent([0x89, 0x50]) };
        _httpClientMock.SendAsync(Arg.Any<HttpRequestMessage>(), Arg.Any<CancellationToken>()).Returns(Task.FromResult(png));

        _ = await _client.GetQrCodeLinkAsync("device", cancellationToken: TestContext.Current.CancellationToken);

        await _httpClientMock.Received(1).SendAsync(Arg.Any<HttpRequestMessage>(), Arg.Any<CancellationToken>());
    }

    [Fact(Timeout = 5000)]
    public async Task GetRawDeviceLinkAsync_CallsHttpClient()
    {
        SetupJsonResponse();

        _ = await _client.GetRawDeviceLinkAsync("device", cancellationToken: TestContext.Current.CancellationToken);

        await _httpClientMock.Received(1).SendAsync(Arg.Any<HttpRequestMessage>(), Arg.Any<CancellationToken>());
    }
}
