using Signal.Bot.Polling;
using Signal.Bot.Types;
using Signal.Bot.UnitTests.Utils;

namespace Signal.Bot.UnitTests.Polling;

public class PollingExtensionsTests : BotTestBase
{
    private sealed class DummyHandler : IReceivedMessageHandler
    {
        private readonly TaskCompletionSource<Error> _errorReceived =
            new(TaskCreationOptions.RunContinuationsAsynchronously);

        public Task<Error> ErrorReceived => _errorReceived.Task;

        public Task HandleAsync(ISignalBotClient client, ReceivedMessage message, CancellationToken cancellationToken)
            => Task.CompletedTask;

        public Task HandleErrorAsync(ISignalBotClient client, Error error, CancellationToken cancellationToken)
        {
            _errorReceived.TrySetResult(error);
            return Task.CompletedTask;
        }
    }

    [Fact(Timeout = 5000)]
    public async Task ReceiveAsync_WithHandlerAndCancelledToken_ReturnsDisposable()
    {
        using var ctsCanceled = new CancellationTokenSource();
        using var cts =
            CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken, ctsCanceled.Token);

        await ctsCanceled.CancelAsync();

        var disposable = await _client.ReceiveAsync(new DummyHandler(), cancellationToken: cts.Token);

        Assert.IsType<SignalBotReceiver>(disposable);
        await disposable.DisposeAsync();
    }

    [Fact(Timeout = 5000)]
    public async Task StartReceiving_WithHandlerAndCancelledToken_ReportsCancellationAsFailure()
    {
        using var ctsCanceled = new CancellationTokenSource();
        using var cts =
            CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken, ctsCanceled.Token);

        await ctsCanceled.CancelAsync();
        var handler = new DummyHandler();

        _client.StartReceiving(handler, cancellationToken: cts.Token);

        var error = await handler.ErrorReceived.WaitAsync(
            TimeSpan.FromSeconds(3),
            TestContext.Current.CancellationToken);
        Assert.Equal(FailureSource.Failed, error.Source);
        Assert.IsAssignableFrom<OperationCanceledException>(error.Exception);
    }
}
