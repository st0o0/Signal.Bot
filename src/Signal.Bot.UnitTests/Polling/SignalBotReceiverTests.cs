using System.Net.WebSockets;
using NSubstitute;
using R3;
using Signal.Bot.Serialization;
using WebSocket.Rx;

namespace Signal.Bot.UnitTests.Polling;

public class SignalBotReceiverTests
{
    private readonly ISignalBotClient _mockClient;
    private readonly IReceivedMessageHandler _mockHandler;
    private readonly IReactiveWebSocketClient _mockWebSocket;

    public SignalBotReceiverTests()
    {
        _mockClient = Substitute.For<ISignalBotClient>();
        _mockHandler = Substitute.For<IReceivedMessageHandler>();
        _mockWebSocket = Substitute.For<IReactiveWebSocketClient>();

        _mockClient.BaseUrl.Returns("localhost:8080");
        _mockClient.Number.Returns("+1234567890");
        _mockClient.JsonSerializerOptions.Returns(JsonBotAPI.Options);

        _mockWebSocket.MessageReceived.Returns(Observable.Empty<Message>());
        _mockWebSocket.ConnectionHappened.Returns(Observable.Empty<Connected>());
        _mockWebSocket.DisconnectionHappened.Returns(Observable.Empty<Disconnected>());
        _mockWebSocket.StartAsync().Returns(Task.CompletedTask);
        _mockWebSocket.StopAsync(Arg.Any<WebSocketCloseStatus>(), Arg.Any<string>()).Returns(Task.FromResult(true));
    }

    [Fact]
    public void Constructor_WithNullClient_ThrowsArgumentNullException()
    {
        // Act & Assert
        var exception = Assert.Throws<ArgumentNullException>(() =>
            new SignalBotReceiver(null!));

        Assert.Equal("client", exception.ParamName);
    }

    [Fact]
    public void Constructor_WithValidClient_CreatesInstance()
    {
        // Act
        var receiver = new SignalBotReceiver(_mockClient);

        // Assert: construction has no side effects on the client
        Assert.Empty(_mockClient.ReceivedCalls());
        Assert.IsType<SignalBotReceiver>(receiver);
    }

    [Fact(Timeout = 5000)]
    public async Task StartReceivingAsync_WithNullHandler_ThrowsArgumentNullException()
    {
        // Arrange
        var receiver = new SignalBotReceiver(_mockClient);

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentNullException>(async () =>
            await receiver.StartReceivingAsync(null!, cancellationToken: TestContext.Current.CancellationToken));
    }

    [Fact(Timeout = 5000)]
    public async Task StartReceivingAsync_WithValidParameters_ReturnsDisposable()
    {
        // Arrange
        var receiver = new SignalBotReceiver(_mockClient, _mockWebSocket);

        // Act
        var disposable = await receiver.StartReceivingAsync(
            _mockHandler,
            cancellationToken: TestContext.Current.CancellationToken);

        // Assert: the receiver hands itself back and started the injected websocket exactly once
        Assert.Same(receiver, disposable);
        await _mockWebSocket.Received(1).StartAsync(TestContext.Current.CancellationToken);

        // Cleanup
        await disposable.DisposeAsync();
        await _mockWebSocket.Received(1).StopAsync(WebSocketCloseStatus.NormalClosure, "Disposed", Arg.Any<CancellationToken>());
    }

    [Fact(Timeout = 5000)]
    public async Task StartReceivingAsync_ConfiguresWebSocketUri_Correctly()
    {
        // Arrange
        _mockClient.BaseUrl.Returns("test.server.com");
        _mockClient.Number.Returns("+9876543210");

        var receiver = new SignalBotReceiver(_mockClient, _mockWebSocket);

        // Act
        await receiver.StartReceivingAsync(
            _mockHandler,
            options => options.WithTimeout(TimeSpan.FromMilliseconds(100)),
            TestContext.Current.CancellationToken);

        // Assert
        _ = _mockClient.Received(1).BaseUrl;
        _ = _mockClient.Received(1).Number;
    }

    [Fact(Timeout = 5000)]
    public async Task StartReceivingAsync_WithCancellationToken_RespectsToken()
    {
        // Arrange
        var receiver = new SignalBotReceiver(_mockClient, _mockWebSocket);
        using var ctsCanceled = new CancellationTokenSource();
        using var cts =
            CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken, ctsCanceled.Token);

        await ctsCanceled.CancelAsync();

        _mockHandler
            .HandleErrorAsync(Arg.Any<ISignalBotClient>(), Arg.Any<Error>(), Arg.Any<CancellationToken>())
            .Returns(Task.CompletedTask);

        // Act
        var disposable = await receiver.StartReceivingAsync(_mockHandler, cancellationToken: cts.Token);

        // Assert: the (already cancelled) token is forwarded to the websocket start, nothing is reported as error
        Assert.Same(receiver, disposable);
        await _mockWebSocket.Received(1).StartAsync(cts.Token);
        await _mockHandler.DidNotReceiveWithAnyArgs()
            .HandleErrorAsync(default!, default!, CancellationToken.None);
    }

    [Fact(Timeout = 5000)]
    public async Task StartReceivingAsync_WithReceiverOptions_AppliesConfiguration()
    {
        // Arrange
        var receiver = new SignalBotReceiver(_mockClient, _mockWebSocket);
        var configureInvocations = 0;
        ReceiverOptionsBuilder? receivedBuilder = null;

        // Act
        await receiver.StartReceivingAsync(
            _mockHandler,
            options =>
            {
                configureInvocations++;
                receivedBuilder = options;
                options.WithTimeout(TimeSpan.FromMilliseconds(100));
            },
            TestContext.Current.CancellationToken);

        // Assert: the configure delegate runs exactly once, with a builder, before the websocket is started
        Assert.Equal(1, configureInvocations);
        Assert.NotNull(receivedBuilder);
        await _mockWebSocket.Received(1).StartAsync(TestContext.Current.CancellationToken);
    }

    [Fact(Timeout = 5000)]
    public async Task Dispose_CleansUpResources_Properly()
    {
        // Arrange
        var receiver = new SignalBotReceiver(_mockClient, _mockWebSocket);

        await receiver.StartReceivingAsync(
            _mockHandler,
            cancellationToken: TestContext.Current.CancellationToken);

        // Act - double dispose is idempotent
        await receiver.DisposeAsync();
        await receiver.DisposeAsync();

        // Assert: the websocket is stopped and disposed exactly once
        await _mockWebSocket.Received(1).StopAsync(WebSocketCloseStatus.NormalClosure, "Disposed", Arg.Any<CancellationToken>());
        await _mockWebSocket.Received(1).DisposeAsync();
    }

    [Fact]
    public void Receiver_ImplementsIAsyncDisposable()
    {
        // Arrange
        var receiver = new SignalBotReceiver(_mockClient);

        // Assert
        Assert.IsType<IAsyncDisposable>(receiver, exactMatch: false);
    }
}
