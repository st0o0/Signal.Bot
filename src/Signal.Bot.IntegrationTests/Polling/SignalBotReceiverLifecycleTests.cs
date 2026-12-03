using System.Text.Json;
using NSubstitute;
using Signal.Bot.IntegrationTests.Utils;
using Signal.Bot.Serialization;
using Signal.Bot.Types;

namespace Signal.Bot.IntegrationTests.Polling;

public class SignalBotReceiverLifecycleTests : ReceiverIntegrationTestBase
{
    [Fact(Timeout = 5000)]
    public async Task Should_Stop_Processing_After_Cancellation()
    {
        // Arrange
        using var ctsCanceled = new CancellationTokenSource();
        using var cts = CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken, ctsCanceled.Token);
        var processedAfterCancel = false;
        var firstMessageTcs = new TaskCompletionSource<bool>();

        _mockHandler.HandleAsync(
                Arg.Any<ISignalBotClient>(),
                Arg.Any<ReceivedMessage>(),
                Arg.Any<CancellationToken>())
            .Returns(callInfo =>
            {
                var ct = callInfo.ArgAt<CancellationToken>(2);
                if (ct.IsCancellationRequested)
                {
                    processedAfterCancel = true;
                }
                else
                {
                    firstMessageTcs.SetResult(true);
                }

                return Task.CompletedTask;
            });

        await _testServer.StartAsync(TestContext.Current.CancellationToken);
        var receiver = new SignalBotReceiver(_mockClient);
        await receiver.StartReceivingAsync(_mockHandler, cancellationToken: cts.Token);

        // Act
        await _testServer.SendMessageAsync(JsonSerializer.Serialize(CreateTestReceivedMessage("Before cancel"),
            JsonBotAPI.Options));
        await firstMessageTcs.Task;

        await ctsCanceled.CancelAsync();

        await _testServer.SendMessageAsync(JsonSerializer.Serialize(CreateTestReceivedMessage("After cancel"),
            JsonBotAPI.Options));

        // Assert
        Assert.False(processedAfterCancel, "Should not process messages after cancellation");

        await receiver.DisposeAsync();
    }
}
