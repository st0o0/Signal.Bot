using NSubstitute;
using Signal.Bot.IntegrationTests.Utils;

namespace Signal.Bot.IntegrationTests.Polling;

public class SignalBotReceiverConnectionTests : ReceiverIntegrationTestBase
{
    [Fact(Timeout = 5000)]
    public async Task Should_Connect_To_WebSocket_Server()
    {
        // Arrange
        var connectionTcs = new TaskCompletionSource<bool>();
        _testServer.OnClientConnected += () =>
        {
            connectionTcs.SetResult(true);
            return Task.CompletedTask;
        };

        await _testServer.StartAsync(TestContext.Current.CancellationToken);
        var receiver = new SignalBotReceiver(_mockClient);

        // Act
        await receiver.StartReceivingAsync(_mockHandler, cancellationToken: TestContext.Current.CancellationToken);

        // Assert
        var connected = await connectionTcs.Task;
        Assert.True(connected, "Client should connect to server");

        await receiver.DisposeAsync();
    }

    [Fact(Timeout = 5000)]
    public async Task Should_Handle_Server_Disconnect()
    {
        // Arrange
        var disconnectTcs = new TaskCompletionSource<bool>();

        _mockHandler.HandleErrorAsync(
                Arg.Any<ISignalBotClient>(),
                Arg.Is<Error>(e => e.Source == FailureSource.DisconnectionHappened),
                Arg.Any<CancellationToken>())
            .Returns(Task.CompletedTask)
            .AndDoes(_ => disconnectTcs.SetResult(true));

        await _testServer.StartAsync(TestContext.Current.CancellationToken);
        var receiver = new SignalBotReceiver(_mockClient);
        await receiver.StartReceivingAsync(_mockHandler, cancellationToken: TestContext.Current.CancellationToken);

        // Act
        await _testServer.DisconnectAsync();

        // Assert
        var completed = await disconnectTcs.Task.WaitAsync(
            TimeSpan.FromSeconds(5),
            TestContext.Current.CancellationToken);
        Assert.True(completed, "Should handle disconnect");

        await receiver.DisposeAsync();
    }

    [Fact(Timeout = 5000)]
    public async Task Should_Dispose_Cleanly()
    {
        // Arrange
        var connectedTcs = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var disconnectedTcs = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        _testServer.OnClientConnected += () =>
        {
            connectedTcs.TrySetResult();
            return Task.CompletedTask;
        };
        _testServer.OnClientDisconnected += () =>
        {
            disconnectedTcs.TrySetResult();
            return Task.CompletedTask;
        };

        await _testServer.StartAsync(TestContext.Current.CancellationToken);
        var receiver = new SignalBotReceiver(_mockClient);
        await receiver.StartReceivingAsync(_mockHandler, cancellationToken: TestContext.Current.CancellationToken);
        await connectedTcs.Task.WaitAsync(TimeSpan.FromSeconds(3), TestContext.Current.CancellationToken);

        // Act
        await receiver.DisposeAsync();

        // Assert: disposing closes the socket normally, which the server observes as a disconnect
        await disconnectedTcs.Task.WaitAsync(TimeSpan.FromSeconds(3), TestContext.Current.CancellationToken);
        Assert.True(disconnectedTcs.Task.IsCompletedSuccessfully);
    }
}
