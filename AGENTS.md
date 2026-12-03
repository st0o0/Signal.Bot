# AGENTS.md

## Project

Signal.Bot -- typed C# NuGet client for the
[signal-cli REST API](https://github.com/bbernhard/signal-cli-rest-api).
Wraps every signal-cli endpoint as a strongly-typed request record, with R3
Observable streams for real-time message reception via WebSocket. AOT-compatible,
source-generated System.Text.Json serialization.

## Conventions reference

Anvil (https://anvil.st0o0.net) is binding for all C# in this repository. It is a requirement, not background reading.

- Index of pages: https://anvil.st0o0.net/llms.txt (full text: https://anvil.st0o0.net/llms-full.txt)
- Look conventions and library docs up with the `snotra` MCP tools (`search_docs`, `read_page`, `list_pages`) before fetching URLs; the sources are listed in `.snotra.json`.
- Read the matching Anvil page before writing or changing code in an area. If the `anvil` Claude Code plugin is installed it hands the page over on the first edit per topic; otherwise read it yourself.
- When delegating C# work to a subagent, state in the prompt that Anvil is binding.

Below are Signal.Bot-specific extensions and overrides. When a rule here conflicts with Anvil, this file wins.

## Hard rules

These rules are binding and repeat the most-violated parts of Anvil. They are not the whole of Anvil: read the matching page (snotra `read_page`) before working in an area.

### Always

- Every new enum starts with `Unknown = 0`; every member of a persistence enum has an explicit `int` value that is never changed, reused or reordered.
- Convert between enum types only with an exhaustive `switch` expression whose `_ => throw new ArgumentOutOfRangeException(...)` arm covers `Unknown`; never `(Target)(int)source`.
- Never use `string` for a value from a known finite set and never call `.ToString()` on an enum in a response.
- Never modify `.editorconfig` (no custom style or naming rules, no severity changes), add `<NoWarn>` or `#pragma warning disable`; fix the code. The build stays at 0 warnings; run `dotnet format` after editing `.cs` files.
- Add and remove packages only with `dotnet add package` / `dotnet remove package`, never by editing `.csproj` or `Directory.Packages.props` by hand.
- No `async void`, `.Result` or `.Wait()`; pass a `CancellationToken` through wherever the signature allows one; inject `TimeProvider`, never read `DateTime.Now` / `DateTime.UtcNow`.
- Tests assert the exact value (never only "not null" or "did not throw"), never use `Thread.Sleep` / `Task.Delay`, and pass `TestContext.Current.CancellationToken`.

Details: `/csharp/coding-standards/`, `/csharp/async-patterns/`, `/csharp/type-design/`, `/csharp/enum-conventions/`, `/testing/philosophy/`, `/testing/assertions/`, `/getting-started/project-scaffolding/`.

## Solution structure

```
src/
  Signal.slnx
  Signal.Bot/                    # Core library (NuGet package)
  Signal.Bot.UnitTests/          # Unit tests (NSubstitute)
  Signal.Bot.IntegrationTests/   # Integration tests (WireMock.Net)
  Signal.Bot.Example/            # ASP.NET Core example app (PublishAot)
  Signal.Bot.Example.Env/        # Aspire AppHost for example
docs/                            # VitePress documentation site
```

## Build & test

All commands run from repo root:

```powershell
dotnet build src/Signal.slnx
dotnet test --solution src/Signal.slnx
```

Solution file: `src/Signal.slnx`. Base project structure rules (.slnx, CPM,
global.json): see Anvil project structure conventions.

## Architecture guardrails

- **AOT compatibility is non-negotiable.** `IsAotCompatible=true` and
  `EnableTrimAnalyzer=true` are set. Never use reflection-based serialization,
  `dynamic`, `Activator.CreateInstance`, or any type not registered in
  `JsonBotSerializerContext` (internal on purpose: the generated context must not
  be part of the public API; tests reach it via `InternalsVisibleTo`).
- **Public API is pinned by `Microsoft.CodeAnalysis.PublicApiAnalyzers`.** A new
  public member goes into `src/Signal.Bot/PublicAPI.Unshipped.txt` (IDE code fix or
  `dotnet format analyzers --diagnostics RS0016`). Removing or changing a shipped
  member is a breaking change: it needs a `*REMOVED*` entry and a `feat!`/`fix!`
  commit. At release the unshipped entries move to `PublicAPI.Shipped.txt`. A NEW
  overload with optional parameters next to an existing one triggers RS0026; do not
  suppress it, use distinct overloads without optional parameters instead.
- **Wire-format contracts.** Never remove or change `[JsonPropertyName]`
  attributes on existing properties. These are the API wire format.
- **Serializer context registration.** Every new serializable type (request or
  response) must be registered as `[JsonSerializable(typeof(T))]` in
  `JsonBotSerializerContext`. Collection types too (e.g. `List<T>`).
- **Dependency-light library.** Do not add NuGet packages without good reason.
  This is a library consumed by others.
- **No real API calls in tests.** Unit tests mock HttpClient via NSubstitute.
  Integration tests use WireMock.Net. Never call the real Signal API.

## Request/Response pattern

Every API call is a `record` inheriting `RequestBase` (no response body) or
`RequestBase<TResponse>` (typed response). The base record takes the API
endpoint path and HTTP method (defaults to POST):

```csharp
// GET request with typed response
public record GetAccountsRequest() : RequestBase<List<string>>("v1/accounts", HttpMethod.Get);

// POST request with typed response
public record SendMessageRequest() : RequestBase<Acknowledged>("v2/send")
{
    [JsonPropertyName("message")]
    public string? Message { get; set; }

    [JsonPropertyName("recipients")]
    public string[]? Recipients { get; set; }
}
```

### Request pipeline

- **Response type is honest.** An endpoint that answers without a body (204, or 200/201 with an empty
  body) derives from `RequestBase` and is sent with the `Task`-returning `SendRequestAsync(IRequest, ...)`.
  An endpoint with a body derives from `RequestBase<TResponse>`; an empty body or a JSON `null` for it is a
  `RequestException` (never `default`/`null`). Do not use placeholder response types (`object`, `string`).
  Check the upstream handler in `api.go` for the real status and body, the swagger file is not always right.
- **Every request property is exactly one of three things**: a body property (`[JsonPropertyName]`), a route value
  (primary constructor parameter with `[property: JsonIgnore]`, part of `MethodName`) or a query parameter
  (`[JsonIgnore]` plus the internal `[QueryParameter("name")]` marker). `RequestShapeTests` enforces this.
  `[JsonIgnore]` and `required` cannot be combined (System.Text.Json throws), so query properties are not `required`.
- **Query parameters** are written by overriding `AddQueryParameters(IQueryParameterRegistry)` in the request: add
  every parameter that is set and omit `null`. `QueryParameterRegistry` escapes names and values
  (`+` becomes `%2B`), writes booleans as `true`/`false` (the server rejects `True`) and uses the invariant culture.
  `SendAsync`/`SendRequestAsync` append the registry a caller passes after the request's own parameters.
- **Body rule.** `ToHttpContent()` returns `null` (no body, no `Content-Type`) for GET and for requests without
  body properties; DELETE requests send a body only where upstream defines one (group admins/members, pin-message,
  polls, reactions, typing indicator, remote delete, local data).

### Adding a new API endpoint

1. Create the request record in `Requests/` (inherit `RequestBase` or
   `RequestBase<TResponse>`)
2. Create response type in `Types/` if needed
3. Add `[JsonSerializable(typeof(...))]` to `JsonBotSerializerContext` for
   request, response, and any collection types
4. Add extension method on `ISignalBotClient` in `Signal.Bot` namespace
5. Add unit test (inherit `BotTestBase`)
6. Add integration test (inherit `IntegrationTestBase`)

## Namespaces

- `Signal.Bot` -- core interfaces, client, options, extension methods
- `Signal.Bot.Args` -- event arguments
- `Signal.Bot.Exceptions` -- custom exceptions
- `Signal.Bot.Internal` -- internal helpers (InternalsVisibleTo test projects)
- `Signal.Bot.Polling` -- WebSocket receiver, polling
- `Signal.Bot.Requests` -- API request records
- `Signal.Bot.Serialization` -- JSON converters, serializer context
- `Signal.Bot.Types` -- API response/DTO types

## C# conventions

Base rules: see Anvil C# Conventions. Additional Signal.Bot rules:

- `record` for all DTOs (requests and types) with `{ get; set; }` properties.
- XML doc comments on all public APIs (`GenerateDocumentationFile=true`).
- `[JsonPropertyName("snake_case")]` on all serialized properties.
- `ConfigureAwait(false)` on all async calls in the library.

## Test conventions

Base assertion and test philosophy rules: see Anvil Testing conventions.
Signal.Bot-specific patterns:

### Unit tests

- Inherit `BotTestBase` for client tests.
- Use `SetupJsonResponse(json)` or `SetupResponse(statusCode)` for mock setup.
- Async tests: `[Fact(Timeout = 5000)]` with `TestContext.Current.CancellationToken`.
- Sync tests: plain `[Fact]` (no Timeout - xUnit1069 warns when Timeout is set
  without observing `CancellationToken`).
- Assert with `HttpClientMock.Received(1).SendAsync(Arg.Is<HttpRequestMessage>(req => ...))`
  — specify the exact method/route/body expected, not just that a call
  happened.

### Integration tests

- Inherit `IntegrationTestBase` for HTTP tests (WireMock).
- Inherit `ReceiverIntegrationTestBase` for WebSocket/receiver tests.
- Implement `IAsyncDisposable`.
- Use `MockServer` for request/response setup.
- Async facts with appropriate timeout: `[Fact(Timeout = 15000)]` or higher.
- Constants: `BotNumber = "+491701234567"`, `RecipientNumber = "+491709876543"`.

## Commits & CI

- Conventional commits enforced by commitlint: `feat:`, `fix:`, `chore:`,
  `refactor:`, `ci:`, `docs:`.
- CI runs on PRs: `dotnet-ci.yml` (build + test) and `commitlint.yml`.
- Releases via release-please -> NuGet publish.
- Security: Trivy FS scan on dependency changes + weekly schedule.

## Tech stack

- .NET 10 (`net10.0`), C# latest
- Central Package Management (`Directory.Packages.props`)
- R3 (reactive streams), WebSocket.Rx (WebSocket client)
- xunit v3 (`xunit.v3.mtp-v2`), NSubstitute, WireMock.Net
- Source-generated System.Text.Json (`JsonBotSerializerContext`)
- SourceLink, embedded debug symbols

## References

- signal-cli REST API: https://github.com/bbernhard/signal-cli-rest-api
- signal-cli REST API swagger: https://bbernhard.github.io/signal-cli-rest-api/
