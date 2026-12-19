---
paths:
  - "src/Signal.Bot.UnitTests/**"
  - "src/Signal.Bot.IntegrationTests/**"
---

# Tests

## Test conventions

Base assertion and test philosophy rules: see Anvil Testing conventions.
Signal.Bot-specific patterns:

### Unit tests

- Inherit `BotTestBase` for client tests.
- Use `SetupJsonResponse(json)` or `SetupResponse(statusCode)` for mock setup.
- Async tests: `[Fact(Timeout = 5000)]` with `TestContext.Current.CancellationToken`.
- Sync tests: plain `[Fact]` (no Timeout - xUnit1069 warns when Timeout is set
  without observing `CancellationToken`).
- Assert with `_httpClientMock.Received(1).SendAsync(Arg.Is<HttpRequestMessage>(req => ...))`
  — specify the exact method/route/body expected, not just that a call
  happened.

### Integration tests

- Inherit `IntegrationTestBase` for HTTP tests (WireMock).
- Inherit `ReceiverIntegrationTestBase` for WebSocket/receiver tests.
- Implement `IAsyncDisposable`.
- Use `_mockServer` for request/response setup.
- Async facts with appropriate timeout: `[Fact(Timeout = 15000)]` or higher.
- Constants: `BotNumber = "+491701234567"`, `RecipientNumber = "+491709876543"`.
